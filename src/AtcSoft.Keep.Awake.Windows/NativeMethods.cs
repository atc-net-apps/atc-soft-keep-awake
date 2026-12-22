[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

namespace AtcSoft.Keep.Awake.Windows;

internal static partial class NativeMethods
{
    internal const uint EsContinuous = 0x80000000;
    internal const uint EsSystemRequired = 0x00000001;
    internal const uint EsDisplayRequired = 0x00000002;

    internal const uint InputMouse = 0;
    internal const uint MouseEventFMove = 0x0001;

    [LibraryImport("kernel32.dll")]
    internal static partial uint SetThreadExecutionState(uint esFlags);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool GetLastInputInfo(ref LastInputInfo plii);

    [LibraryImport("user32.dll")]
    internal static partial uint SendInput(
        uint cInputs,
        ref Input pInputs,
        int cbSize);

    [StructLayout(LayoutKind.Sequential)]
    internal struct LastInputInfo
    {
        public uint CbSize;
        public uint DwTime;
    }

    /// <summary>
    /// The Win32 INPUT struct, mouse variant only. No padding fields: on x64 its size must be 40,
    /// or SendInput rejects it and returns 0.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Input
    {
        public uint Type;
        public MouseInput Mi;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct MouseInput
    {
        public int Dx;
        public int Dy;
        public uint MouseData;
        public uint DwFlags;
        public uint Time;
        public nint DwExtraInfo;
    }
}