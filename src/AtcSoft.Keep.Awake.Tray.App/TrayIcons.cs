namespace AtcSoft.Keep.Awake.Tray.App;

/// <summary>
/// The tray icons: green when keeping the PC awake, amber when paused for office hours, grey when off.
/// </summary>
internal static class TrayIcons
{
    public static Icon Active { get; } = Load("TrayActive.ico");

    public static Icon Paused { get; } = Load("TrayPaused.ico");

    public static Icon Off { get; } = Load("TrayOff.ico");

    private static Icon Load(string resourceName)
    {
        using var stream = typeof(TrayIcons).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded icon '{resourceName}' is missing.");
        return new Icon(stream, SystemInformation.SmallIconSize);
    }
}