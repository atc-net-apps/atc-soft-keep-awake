namespace AtcSoft.Keep.Awake;

/// <summary>
/// The operating system calls the controller needs. All calls must be made on the same (UI) thread,
/// because the keep-awake request belongs to the calling thread.
/// </summary>
public interface ISystemPower
{
    /// <summary>Asks the system to keep the PC and the display awake until <see cref="Release"/> is called.</summary>
    /// <returns><see langword="true"/> if the system accepted the request.</returns>
    bool KeepAwake();

    /// <summary>Clears the request made by <see cref="KeepAwake"/>.</summary>
    /// <returns><see langword="true"/> if the system accepted the call.</returns>
    bool Release();

    /// <summary>Gets the time since the last keyboard or mouse input.</summary>
    /// <returns>The idle time.</returns>
    TimeSpan GetIdleTime();

    /// <summary>Sends a zero-distance mouse move, which resets the idle timer without moving the cursor.</summary>
    /// <returns><see langword="true"/> if the input was sent; <see langword="false"/> if it was blocked, for example on the lock screen.</returns>
    bool NudgeMouse();
}