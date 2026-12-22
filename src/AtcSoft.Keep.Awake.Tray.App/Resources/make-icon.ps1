param([string]$OutFile, [string]$Color = '#2E9E44', [string]$Sizes = '16 24 32 48 256')
Add-Type -AssemblyName System.Drawing
$frameSizes = ($Sizes -split '[,\s]+' | Where-Object { $_ } | ForEach-Object { [int]$_ })
$frames = foreach ($s in $frameSizes) {
  $bmp = New-Object System.Drawing.Bitmap $s, $s, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.SmoothingMode = 'AntiAlias'
  $g.Clear([System.Drawing.Color]::Transparent)
  $pad = [Math]::Max(1, [int]($s / 16))
  $fill = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($Color))
  $g.FillEllipse($fill, $pad, $pad, $s - 2 * $pad - 1, $s - 2 * $pad - 1)
  $ringWidth = [Math]::Max(1.5, $s / 10)
  $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::White), $ringWidth
  $inset = $s * 0.3
  $g.DrawEllipse($pen, $inset, $inset, $s - 2 * $inset - 1, $s - 2 * $inset - 1)
  $g.Dispose()
  $ms = New-Object System.IO.MemoryStream
  if ($s -ge 256) {
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
  } else {
    # Classic DIB frame: BITMAPINFOHEADER (height doubled), bottom-up BGRA rows, then an all-zero AND mask.
    $bw = New-Object System.IO.BinaryWriter $ms
    $maskRow = [int]([Math]::Ceiling($s / 32.0) * 4)
    $bw.Write([UInt32]40); $bw.Write([Int32]$s); $bw.Write([Int32](2 * $s)); $bw.Write([UInt16]1); $bw.Write([UInt16]32)
    $bw.Write([UInt32]0); $bw.Write([UInt32]($s * $s * 4 + $maskRow * $s)); $bw.Write([Int32]0); $bw.Write([Int32]0); $bw.Write([UInt32]0); $bw.Write([UInt32]0)
    $rect = New-Object System.Drawing.Rectangle 0, 0, $s, $s
    $bd = $bmp.LockBits($rect, 'ReadOnly', ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb))
    $pixels = New-Object byte[] ($bd.Stride * $s)
    [System.Runtime.InteropServices.Marshal]::Copy($bd.Scan0, $pixels, 0, $pixels.Length)
    $bmp.UnlockBits($bd)
    for ($y = $s - 1; $y -ge 0; $y--) { $bw.Write($pixels, $y * $bd.Stride, $s * 4) }
    $bw.Write((New-Object byte[] ($maskRow * $s)))
    $bw.Flush()
  }
  $bmp.Dispose()
  ,@($s, $ms.ToArray())
}
$out = New-Object System.IO.MemoryStream
$w = New-Object System.IO.BinaryWriter $out
$w.Write([UInt16]0); $w.Write([UInt16]1); $w.Write([UInt16]$frames.Count)
$offset = 6 + 16 * $frames.Count
foreach ($f in $frames) {
  $s = $f[0]; $data = $f[1]
  $dim = if ($s -ge 256) { 0 } else { $s }
  $w.Write([byte]$dim); $w.Write([byte]$dim); $w.Write([byte]0); $w.Write([byte]0)
  $w.Write([UInt16]1); $w.Write([UInt16]32)
  $w.Write([UInt32]$data.Length); $w.Write([UInt32]$offset)
  $offset += $data.Length
}
foreach ($f in $frames) { $w.Write([byte[]]$f[1]) }
$w.Flush()
[System.IO.File]::WriteAllBytes($OutFile, $out.ToArray())
"wrote $OutFile ($($out.Length) bytes, $($frames.Count) frames)"
