namespace AtcSoft.Keep.Awake.Windows;

/// <summary>
/// <see cref="ISystemPower"/> on top of the Win32 API.
/// </summary>
public sealed class Win32SystemPower : ISystemPower
{
    /// <inheritdoc/>
    /// <remarks>SetThreadExecutionState returns the previous state, or 0 when it fails.</remarks>
    public bool KeepAwake()
        => NativeMethods.SetThreadExecutionState(
            NativeMethods.EsContinuous | NativeMethods.EsSystemRequired | NativeMethods.EsDisplayRequired) != 0;

    public bool Release()
        => NativeMethods.SetThreadExecutionState(NativeMethods.EsContinuous) != 0;

    public TimeSpan GetIdleTime()
    {
        var info = new NativeMethods.LastInputInfo
        {
            CbSize = (uint)Marshal.SizeOf<NativeMethods.LastInputInfo>(),
        };

        if (!NativeMethods.GetLastInputInfo(ref info))
        {
            return TimeSpan.Zero;
        }

        // Both values are milliseconds since boot that wrap after 49.7 days; unsigned subtraction handles the wrap.
        var idleMilliseconds = unchecked((uint)Environment.TickCount - info.DwTime);
        return TimeSpan.FromMilliseconds(idleMilliseconds);
    }

    public bool NudgeMouse()
    {
        var input = new NativeMethods.Input
        {
            Type = NativeMethods.InputMouse,
            Mi = new NativeMethods.MouseInput
            {
                Dx = 0,
                Dy = 0,
                DwFlags = NativeMethods.MouseEventFMove,
            },
        };

        return NativeMethods.SendInput(1, ref input, Marshal.SizeOf<NativeMethods.Input>()) == 1;
    }
}