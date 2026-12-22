namespace AtcSoft.Keep.Awake.Tray.App;

/// <summary>
/// The tray icon, its menu and the 30-second timer that drives <see cref="KeepAwakeController"/>.
/// </summary>
internal sealed class TrayApp : ApplicationContext
{
    private const int TickIntervalMilliseconds = 30_000;
    private const int BalloonTimeoutMilliseconds = 5_000;
    private const string BalloonTitle = "AtcSoft Keep Awake";

    private readonly SettingsStore settings = new(SettingsStore.DefaultPath);
    private readonly KeepAwakeController controller;
    private readonly ContextMenuStrip menu = new();
    private readonly ToolStripMenuItem onItem = new("On");
    private readonly ToolStripMenuItem offItem = new("Off");
    private readonly ToolStripMenuItem homeItem = new("At Home");
    private readonly ToolStripMenuItem officeItem = new("At Office");
    private readonly ToolStripMenuItem exitItem = new("Exit");
    private readonly NotifyIcon notifyIcon = new();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = TickIntervalMilliseconds };
    private readonly SingleInstance singleInstance;
    private readonly SynchronizationContext uiContext;

    public TrayApp(SingleInstance singleInstance)
    {
        ArgumentNullException.ThrowIfNull(singleInstance);

        // The timer and every menu handler run on this UI thread, which owns the keep-awake request.
        // Creating the menu (a control) above installed the WinForms synchronization context for this thread.
        uiContext = SynchronizationContext.Current
            ?? throw new InvalidOperationException("TrayApp must be created on the UI thread.");
        this.singleInstance = singleInstance;
        controller = new KeepAwakeController(new Win32SystemPower(), settings.LoadLocation());

        onItem.Click += (_, _) => controller.TurnOn(DateTime.Now);
        offItem.Click += (_, _) => controller.TurnOff();
        homeItem.Click += (_, _) => ChangeLocation(Location.Home);
        officeItem.Click += (_, _) => ChangeLocation(Location.Office);
        exitItem.Click += (_, _) => ExitThread();

        // "-" makes the menu create (and own) a separator.
        menu.Items.Add(onItem);
        menu.Items.Add(offItem);
        menu.Items.Add("-");
        menu.Items.Add(homeItem);
        menu.Items.Add(officeItem);
        menu.Items.Add("-");
        menu.Items.Add(exitItem);

        notifyIcon.ContextMenuStrip = menu;
        notifyIcon.MouseClick += OnNotifyIconMouseClick;
        controller.StateChanged += (_, _) => RefreshView();
        timer.Tick += (_, _) => controller.Tick(DateTime.Now);
        singleInstance.SecondInstanceStarted += OnSecondInstanceStarted;

        // Logoff, shutdown, and the installer's Restart Manager (on upgrade or uninstall) all end the session for
        // this app. Without a visible window that is the only close request it gets, so exit when it arrives.
        SystemEvents.SessionEnded += OnSessionEnded;

        RefreshView();
        notifyIcon.Visible = true;
        timer.Start();

        // Windows 11 puts new tray icons in the overflow (^), so say where the app is.
        ShowBalloon($"Running in the notification area ({controller.StatusText}). Click the icon to turn it on or off.");
    }

    protected override void ExitThreadCore()
    {
        timer.Stop();
        controller.TurnOff();
        notifyIcon.Visible = false;
        base.ExitThreadCore();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            SystemEvents.SessionEnded -= OnSessionEnded;
            singleInstance.SecondInstanceStarted -= OnSecondInstanceStarted;
            timer.Dispose();
            notifyIcon.Dispose();
            onItem.Dispose();
            offItem.Dispose();
            homeItem.Dispose();
            officeItem.Dispose();
            exitItem.Dispose();
            menu.Dispose();
        }

        base.Dispose(disposing);
    }

    private void OnNotifyIconMouseClick(
        object? sender,
        MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            controller.Toggle(DateTime.Now);
        }
    }

    private void OnSecondInstanceStarted(
        object? sender,
        EventArgs e)
        => uiContext.Post(
            _ => ShowBalloon($"Already running ({controller.StatusText}). Click the icon to turn it on or off."),
            state: null);

    private void OnSessionEnded(
        object? sender,
        SessionEndedEventArgs e)
        => ExitThread();

    private void ShowBalloon(string text)
        => notifyIcon.ShowBalloonTip(BalloonTimeoutMilliseconds, BalloonTitle, text, ToolTipIcon.Info);

    private void ChangeLocation(Location location)
    {
        controller.SetLocation(location, DateTime.Now);

        try
        {
            settings.SaveLocation(location);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // The choice still applies now; it is just not remembered for the next start.
        }
    }

    private void RefreshView()
    {
        notifyIcon.Icon = controller switch
        {
            { IsActive: true } => TrayIcons.Active,
            { IsOn: true } => TrayIcons.Paused,
            _ => TrayIcons.Off,
        };
        notifyIcon.Text = $"Keep Awake: {controller.StatusText}";

        onItem.Checked = controller.IsOn;
        offItem.Checked = !controller.IsOn;
        homeItem.Checked = controller.Location == Location.Home;
        officeItem.Checked = controller.Location == Location.Office;
    }
}