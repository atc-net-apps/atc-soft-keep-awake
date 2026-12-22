namespace AtcSoft.Keep.Awake.Tray.App;

internal static class Program
{
    private const string SingleInstanceName = @"Local\AtcSoft.Keep.Awake";

    [STAThread]
    private static void Main()
    {
        using var singleInstance = SingleInstance.TryAcquire(SingleInstanceName);
        if (singleInstance is null)
        {
            // The running copy has been signalled and shows an "already running" notification.
            return;
        }

        ApplicationConfiguration.Initialize();
        using var trayApp = new TrayApp(singleInstance);
        Application.Run(trayApp);
    }
}