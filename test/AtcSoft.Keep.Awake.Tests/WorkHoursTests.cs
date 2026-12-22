namespace AtcSoft.Keep.Awake.Tests;

public sealed class WorkHoursTests
{
    [Theory]
    [InlineData(6, 59, false)]
    [InlineData(7, 0, true)]
    [InlineData(12, 0, true)]
    [InlineData(16, 59, true)]
    [InlineData(17, 0, false)]
    [InlineData(23, 0, false)]
    public void Contains_Weekday_DependsOnTimeOfDay(
        int hour,
        int minute,
        bool expected)
    {
        // Arrange
        var tuesday = new DateTime(2026, 12, 22, hour, minute, 0, DateTimeKind.Local);

        // Act
        var actual = WorkHours.Contains(tuesday);

        // Assert
        actual.Should().Be(expected);
    }

    [Fact]
    public void Contains_Saturday_ReturnsFalse()
    {
        // Arrange
        var saturday = new DateTime(2026, 12, 26, 10, 0, 0, DateTimeKind.Local);

        // Act
        var actual = WorkHours.Contains(saturday);

        // Assert
        actual.Should().BeFalse();
    }

    [Fact]
    public void Contains_Sunday_ReturnsFalse()
    {
        // Arrange
        var sunday = new DateTime(2026, 12, 27, 10, 0, 0, DateTimeKind.Local);

        // Act
        var actual = WorkHours.Contains(sunday);

        // Assert
        actual.Should().BeFalse();
    }
}