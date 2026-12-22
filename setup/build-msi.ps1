<#
.SYNOPSIS
    Builds the AtcSoft Keep Awake MSI.

.DESCRIPTION
    Publishes the tray app self-contained for win-x64 (so test PCs need no .NET runtime) into
    <repo>\publish, then builds the WiX installer from that folder and prints the MSI path.
    Run it from any folder: paths are resolved from this script's location.

.EXAMPLE
    pwsh -File setup/build-msi.ps1
#>
[CmdletBinding()]
param(
    [ValidateSet('Release', 'Debug')]
    [string] $Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$publishDir = Join-Path $repoRoot 'publish'
$appProject = Join-Path $repoRoot 'src/AtcSoft.Keep.Awake.Tray.App/AtcSoft.Keep.Awake.Tray.App.csproj'
$installerProject = Join-Path $PSScriptRoot 'AtcSoft.Keep.Awake.Installer/AtcSoft.Keep.Awake.Installer.wixproj'

if (Test-Path $publishDir) {
    Remove-Item $publishDir -Recurse -Force
}

Write-Host 'Publishing the tray app (self-contained, win-x64)...'
dotnet publish $appProject --configuration $Configuration --runtime win-x64 --self-contained true --output $publishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE" }

Write-Host 'Building the installer...'
dotnet build $installerProject --configuration $Configuration "-p:PublishDir=$publishDir"
if ($LASTEXITCODE -ne 0) { throw "Installer build failed with exit code $LASTEXITCODE" }

$msi = Get-ChildItem (Join-Path $PSScriptRoot 'AtcSoft.Keep.Awake.Installer/bin') -Filter *.msi -Recurse -ErrorAction SilentlyContinue |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1
if ($null -eq $msi) { throw 'The installer build succeeded, but no .msi file was found under setup/AtcSoft.Keep.Awake.Installer/bin.' }
Write-Host "MSI: $($msi.FullName)"
