namespace AtcSoft.Keep.Awake.Tests;

public sealed class KeepAwakeControllerTests
{
    private static readonly DateTime WeekdayMorning = new(2026, 12, 22, 6, 59, 0, DateTimeKind.Local);
    private static readonly DateTime WeekdayWorkTime = new(2026, 12, 22, 10, 0, 0, DateTimeKind.Local);
    private static readonly DateTime WeekdayEvening = new(2026, 12, 22, 20, 0, 0, DateTimeKind.Local);

    private readonly ISystemPower power = Substitute.For<ISystemPower>();

    [Fact]
    public void TurnOn_AtHome_InWorkHours_IsActive()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        var raised = 0;
        sut.StateChanged += (_, _) => raised++;

        // Act
        sut.TurnOn(WeekdayWorkTime);

        // Assert
        power.Received(1).KeepAwake();
        sut.IsOn.Should().BeTrue();
        sut.IsActive.Should().BeTrue();
        sut.StatusText.Should().Be("On");
        raised.Should().Be(1);
    }

    [Fact]
    public void TurnOn_WhenAlreadyOn_DoesNotCallKeepAwakeAgain()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        sut.TurnOn(WeekdayWorkTime);
        var raised = 0;
        sut.StateChanged += (_, _) => raised++;

        // Act
        sut.TurnOn(WeekdayWorkTime);

        // Assert
        power.Received(1).KeepAwake();
        raised.Should().Be(0);
    }

    [Fact]
    public void TurnOff_WhenAlreadyOff_DoesNothing()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        var raised = 0;
        sut.StateChanged += (_, _) => raised++;

        // Act
        sut.TurnOff();

        // Assert
        power.DidNotReceive().Release();
        raised.Should().Be(0);
    }

    [Fact]
    public void Tick_WhileActive_DoesNotCallKeepAwakeAgainOrRaiseStateChanged()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        sut.TurnOn(WeekdayWorkTime);
        var raised = 0;
        sut.StateChanged += (_, _) => raised++;

        // Act
        sut.Tick(WeekdayWorkTime.AddSeconds(30));

        // Assert
        power.Received(1).KeepAwake();
        raised.Should().Be(0);
    }

    [Fact]
    public void SetLocation_SameLocation_DoesNotRaiseStateChanged()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        sut.TurnOn(WeekdayWorkTime);
        var raised = 0;
        sut.StateChanged += (_, _) => raised++;

        // Act
        sut.SetLocation(Location.Home, WeekdayWorkTime);

        // Assert
        raised.Should().Be(0);
        power.Received(1).KeepAwake();
        power.DidNotReceive().Release();
    }

    [Fact]
    public void TurnOn_AtOffice_InWorkHours_IsPaused()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Office);

        // Act
        sut.TurnOn(WeekdayWorkTime);

        // Assert
        power.DidNotReceive().KeepAwake();
        sut.IsOn.Should().BeTrue();
        sut.IsActive.Should().BeFalse();
        sut.StatusText.Should().Be("On, paused (office hours until 17:00)");
    }

    [Fact]
    public void TurnOn_AtOffice_Evening_IsActive()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Office);

        // Act
        sut.TurnOn(WeekdayEvening);

        // Assert
        power.Received(1).KeepAwake();
        sut.IsActive.Should().BeTrue();
    }

    [Fact]
    public void TurnOff_WhenActive_ReleasesOnce()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        sut.TurnOn(WeekdayWorkTime);

        // Act
        sut.TurnOff();

        // Assert
        power.Received(1).Release();
        sut.IsOn.Should().BeFalse();
        sut.IsActive.Should().BeFalse();
        sut.StatusText.Should().Be("Off");
    }

    [Fact]
    public void TurnOff_WhenPaused_DoesNotRelease()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Office);
        sut.TurnOn(WeekdayWorkTime);

        // Act
        sut.TurnOff();

        // Assert
        power.DidNotReceive().Release();
        sut.IsOn.Should().BeFalse();
        sut.StatusText.Should().Be("Off");
    }

    [Fact]
    public void Toggle_FromOff_TurnsOn()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);

        // Act
        sut.Toggle(WeekdayWorkTime);

        // Assert
        sut.IsOn.Should().BeTrue();
        power.Received(1).KeepAwake();
    }

    [Fact]
    public void Toggle_FromOn_TurnsOff()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        sut.TurnOn(WeekdayWorkTime);

        // Act
        sut.Toggle(WeekdayWorkTime);

        // Assert
        sut.IsOn.Should().BeFalse();
        power.Received(1).Release();
    }

    [Fact]
    public void Tick_AtOffice_Crossing0700_Releases()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Office);
        sut.TurnOn(WeekdayMorning);
        var raised = 0;
        sut.StateChanged += (_, _) => raised++;

        // Act
        sut.Tick(new DateTime(2026, 12, 22, 7, 0, 0, DateTimeKind.Local));

        // Assert
        power.Received(1).Release();
        sut.IsOn.Should().BeTrue();
        sut.IsActive.Should().BeFalse();
        raised.Should().Be(1);
    }

    [Fact]
    public void Tick_AtOffice_Crossing1700_Resumes()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Office);
        sut.TurnOn(new DateTime(2026, 12, 22, 16, 59, 0, DateTimeKind.Local));

        // Act
        sut.Tick(new DateTime(2026, 12, 22, 17, 0, 0, DateTimeKind.Local));

        // Assert
        power.Received(1).KeepAwake();
        sut.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Tick_AtOffice_JumpIntoWorkHours_Releases()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Office);
        sut.TurnOn(new DateTime(2026, 12, 22, 6, 0, 0, DateTimeKind.Local));

        // Act
        sut.Tick(new DateTime(2026, 12, 22, 8, 0, 0, DateTimeKind.Local));

        // Assert
        power.Received(1).Release();
        sut.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Tick_AtOffice_Saturday_StaysActive()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Office);
        sut.TurnOn(new DateTime(2026, 12, 26, 6, 0, 0, DateTimeKind.Local));

        // Act
        sut.Tick(new DateTime(2026, 12, 26, 10, 0, 0, DateTimeKind.Local));

        // Assert
        sut.IsActive.Should().BeTrue();
        power.DidNotReceive().Release();
    }

    [Fact]
    public void SetLocation_ToOffice_InWorkHours_ReleasesImmediately()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        sut.TurnOn(WeekdayWorkTime);

        // Act
        sut.SetLocation(Location.Office, WeekdayWorkTime);

        // Assert
        power.Received(1).Release();
        sut.Location.Should().Be(Location.Office);
        sut.IsActive.Should().BeFalse();
    }

    [Fact]
    public void SetLocation_ToHome_InWorkHours_ResumesImmediately()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Office);
        sut.TurnOn(WeekdayWorkTime);

        // Act
        sut.SetLocation(Location.Home, WeekdayWorkTime);

        // Assert
        power.Received(1).KeepAwake();
        sut.Location.Should().Be(Location.Home);
        sut.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Tick_IdleAtThreshold_DoesNotNudge()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        sut.TurnOn(WeekdayWorkTime);
        power.GetIdleTime().Returns(TimeSpan.FromSeconds(60));

        // Act
        sut.Tick(WeekdayWorkTime);

        // Assert
        power.DidNotReceive().NudgeMouse();
    }

    [Fact]
    public void Tick_IdleOverThreshold_Nudges()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        sut.TurnOn(WeekdayWorkTime);
        power.GetIdleTime().Returns(TimeSpan.FromSeconds(61));

        // Act
        sut.Tick(WeekdayWorkTime);

        // Assert
        power.Received(1).NudgeMouse();
    }

    [Fact]
    public void Tick_WhenPaused_DoesNotNudge()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Office);
        sut.TurnOn(WeekdayWorkTime);
        power.GetIdleTime().Returns(TimeSpan.FromMinutes(10));

        // Act
        sut.Tick(WeekdayWorkTime);

        // Assert
        power.DidNotReceive().NudgeMouse();
    }

    [Fact]
    public void Tick_WhenOff_DoesNothing()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        power.GetIdleTime().Returns(TimeSpan.FromMinutes(10));

        // Act
        sut.Tick(WeekdayWorkTime);

        // Assert
        power.DidNotReceive().NudgeMouse();
        power.DidNotReceive().KeepAwake();
    }

    [Fact]
    public void Tick_NudgeFails_StaysOnWithoutThrowing()
    {
        // Arrange
        var sut = new KeepAwakeController(power, Location.Home);
        sut.TurnOn(WeekdayWorkTime);
        power.GetIdleTime().Returns(TimeSpan.FromMinutes(5));
        power.NudgeMouse().Returns(false);

        // Act
        var act = () => sut.Tick(WeekdayWorkTime);

        // Assert
        act.Should().NotThrow();
        sut.IsOn.Should().BeTrue();
        sut.IsActive.Should().BeTrue();
    }
}