namespace AtcSoft.Keep.Awake.Windows.Tests;

public sealed class SingleInstanceTests
{
    [Fact]
    public void TryAcquire_FirstInstance_ReturnsInstance()
    {
        // Arrange
        var name = UniqueName();

        // Act
        using var actual = SingleInstance.TryAcquire(name);

        // Assert
        actual.Should().NotBeNull();
    }

    [Fact]
    public void TryAcquire_WhileHeld_ReturnsNull()
    {
        // Arrange
        var name = UniqueName();
        using var first = SingleInstance.TryAcquire(name);

        // Act
        using var actual = SingleInstance.TryAcquire(name);

        // Assert
        actual.Should().BeNull();
    }

    [Fact]
    public void TryAcquire_WhileHeld_RaisesSecondInstanceStartedOnTheHolder()
    {
        // Arrange
        var name = UniqueName();
        using var first = SingleInstance.TryAcquire(name);
        using var signalled = new ManualResetEventSlim();
        first!.SecondInstanceStarted += (_, _) => signalled.Set();

        // Act
        using var second = SingleInstance.TryAcquire(name);

        // Assert
        signalled.Wait(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken).Should().BeTrue();
    }

    [Fact]
    public void TryAcquire_AfterHolderDisposed_ReturnsInstance()
    {
        // Arrange
        var name = UniqueName();
        SingleInstance.TryAcquire(name)!.Dispose();

        // Act
        using var actual = SingleInstance.TryAcquire(name);

        // Assert
        actual.Should().NotBeNull();
    }

    private static string UniqueName()
        => $@"Local\AtcSoft.Keep.Awake.Tests.{Guid.NewGuid():N}";
}