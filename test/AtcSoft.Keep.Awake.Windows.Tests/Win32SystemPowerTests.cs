namespace AtcSoft.Keep.Awake.Windows.Tests;

/// <summary>
/// Tests against the real Win32 API. Tests marked <c>Category=Interactive</c> send input, so they need an
/// unlocked, interactive desktop; leave them out on build agents with <c>--filter-not-trait "Category=Interactive"</c>.
/// </summary>
public sealed partial class Win32SystemPowerTests
{
    [Fact]
    [Trait("Category", "Interactive")]
    public void NudgeMouse_Succeeds_AndCursorDoesNotMove()
    {
        // Arrange
        var sut = new Win32SystemPower();
        GetCursorPos(out var before).Should().BeTrue();

        // Act
        var actual = sut.NudgeMouse();

        // Assert
        actual.Should().BeTrue();
        GetCursorPos(out var after).Should().BeTrue();
        after.Should().Be(before);
    }

    [Fact]
    [Trait("Category", "Interactive")]
    public void GetIdleTime_AfterNudge_IsUnderOneSecond()
    {
        // Arrange
        var sut = new Win32SystemPower();
        sut.NudgeMouse().Should().BeTrue();

        // Act
        var actual = sut.GetIdleTime();

        // Assert
        actual.Should().BeLessThan(TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void KeepAwake_IsAcceptedByWindows()
    {
        // Arrange
        var sut = new Win32SystemPower();

        try
        {
            // Act
            var actual = sut.KeepAwake();

            // Assert
            actual.Should().BeTrue();
        }
        finally
        {
            sut.Release();
        }
    }

    [Fact]
    public void Release_AfterKeepAwake_IsAcceptedByWindows()
    {
        // Arrange
        var sut = new Win32SystemPower();
        sut.KeepAwake();

        // Act
        var actual = sut.Release();

        // Assert
        actual.Should().BeTrue();
    }

    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out CursorPoint point);

    [StructLayout(LayoutKind.Sequential)]
    private record struct CursorPoint(int X, int Y);
}