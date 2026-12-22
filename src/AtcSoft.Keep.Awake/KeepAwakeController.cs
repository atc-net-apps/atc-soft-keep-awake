namespace AtcSoft.Keep.Awake;

/// <summary>
/// Decides when the PC must be kept awake and when the idle timer needs a nudge.
/// </summary>
public sealed class KeepAwakeController
{
    public static readonly TimeSpan NudgeAfterIdle = TimeSpan.FromSeconds(60);

    private readonly ISystemPower power;

    public KeepAwakeController(
        ISystemPower power,
        Location location)
    {
        ArgumentNullException.ThrowIfNull(power);

        this.power = power;
        Location = location;
    }

    public event EventHandler? StateChanged;

    public bool IsOn { get; private set; }

    public bool IsActive { get; private set; }

    public Location Location { get; private set; }

    public string StatusText
    {
        get
        {
            if (!IsOn)
            {
                return "Off";
            }

            return IsActive
                ? "On"
                : $"On, paused (office hours until {WorkHours.End:HH\\:mm})";
        }
    }

    public void TurnOn(DateTime now)
    {
        var changed = !IsOn;
        IsOn = true;
        Apply(ShouldBeActive(now), changed);
    }

    public void TurnOff()
    {
        var changed = IsOn;
        IsOn = false;
        Apply(shouldBeActive: false, changed);
    }

    public void Toggle(DateTime now)
    {
        if (IsOn)
        {
            TurnOff();
        }
        else
        {
            TurnOn(now);
        }
    }

    public void SetLocation(
        Location location,
        DateTime now)
    {
        var changed = Location != location;
        Location = location;
        Apply(ShouldBeActive(now), changed);
    }

    public void Tick(DateTime now)
    {
        Apply(ShouldBeActive(now), changed: false);

        if (IsActive && power.GetIdleTime() > NudgeAfterIdle)
        {
            // A failed nudge (for example on the lock screen) is not an error: the next tick tries again.
            _ = power.NudgeMouse();
        }
    }

    private bool ShouldBeActive(DateTime now)
        => IsOn && !(Location == Location.Office && WorkHours.Contains(now));

    private void Apply(
        bool shouldBeActive,
        bool changed)
    {
        if (shouldBeActive != IsActive)
        {
            // The results are ignored on purpose. If Windows refuses the keep-awake request,
            // the mouse nudge still resets the idle timers; a refused release leaves nothing to undo.
            _ = shouldBeActive
                ? power.KeepAwake()
                : power.Release();

            IsActive = shouldBeActive;
            changed = true;
        }

        if (changed)
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}