namespace AtcSoft.Keep.Awake.Windows;

/// <summary>
/// Keeps the app to one running copy per user session, and tells the running copy when another one is started.
/// </summary>
public sealed class SingleInstance : IDisposable
{
    private readonly Mutex mutex;
    private readonly EventWaitHandle activation;
    private readonly RegisteredWaitHandle registration;

    private SingleInstance(
        Mutex mutex,
        EventWaitHandle activation)
    {
        this.mutex = mutex;
        this.activation = activation;
        registration = ThreadPool.RegisterWaitForSingleObject(
            activation,
            (_, _) => SecondInstanceStarted?.Invoke(this, EventArgs.Empty),
            state: null,
            Timeout.Infinite,
            executeOnlyOnce: false);
    }

    /// <summary>
    /// Raised on a thread-pool thread when another copy of the app is started.
    /// </summary>
    public event EventHandler? SecondInstanceStarted;

    /// <summary>
    /// Claims the name for this copy of the app.
    /// </summary>
    /// <param name="name">A session-wide name, for example <c>Local\AtcSoft.Keep.Awake</c>.</param>
    /// <returns>The claim, or <see langword="null"/> when another copy already holds it (that copy is then signalled).</returns>
    public static SingleInstance? TryAcquire(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var namedMutex = new Mutex(initiallyOwned: false, name, out var createdNew);
        var activationEvent = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, name + ".Activate");

        if (createdNew)
        {
            return new SingleInstance(namedMutex, activationEvent);
        }

        activationEvent.Set();
        activationEvent.Dispose();
        namedMutex.Dispose();
        return null;
    }

    public void Dispose()
    {
        registration.Unregister(waitObject: null);
        activation.Dispose();
        mutex.Dispose();
    }
}