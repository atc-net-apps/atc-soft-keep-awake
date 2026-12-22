namespace AtcSoft.Keep.Awake;

/// <summary>
/// Office work hours: Monday to Friday, from <see cref="Start"/> up to (not including) <see cref="End"/>.
/// </summary>
public static class WorkHours
{
    public static readonly TimeOnly Start = new(7, 0);

    public static readonly TimeOnly End = new(17, 0);

    public static bool Contains(DateTime now)
    {
        if (now.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            return false;
        }

        var time = TimeOnly.FromDateTime(now);
        return time >= Start && time < End;
    }
}