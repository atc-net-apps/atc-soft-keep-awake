namespace AtcSoft.Keep.Awake.Tests;

public sealed class SettingsStoreTests
{
    [Fact]
    public void LoadLocation_MissingFile_ReturnsOffice()
    {
        // Arrange
        var folder = Directory.CreateTempSubdirectory("keep-awake-");

        try
        {
            var sut = new SettingsStore(Path.Combine(folder.FullName, "settings.json"));

            // Act
            var actual = sut.LoadLocation();

            // Assert
            actual.Should().Be(Location.Office);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void LoadLocation_CorruptFile_ReturnsOffice()
    {
        // Arrange
        var folder = Directory.CreateTempSubdirectory("keep-awake-");

        try
        {
            var path = Path.Combine(folder.FullName, "settings.json");
            File.WriteAllText(path, "not json");
            var sut = new SettingsStore(path);

            // Act
            var actual = sut.LoadLocation();

            // Assert
            actual.Should().Be(Location.Office);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("{\"location\":2}")]
    [InlineData("{\"location\":\"7\"}")]
    public void LoadLocation_UndefinedValue_ReturnsOffice(string json)
    {
        // Arrange
        var folder = Directory.CreateTempSubdirectory("keep-awake-");

        try
        {
            var path = Path.Combine(folder.FullName, "settings.json");
            File.WriteAllText(path, json);
            var sut = new SettingsStore(path);

            // Act
            var actual = sut.LoadLocation();

            // Assert
            actual.Should().Be(Location.Office);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void SaveLocation_ThenLoad_RoundTrips()
    {
        // Arrange
        var folder = Directory.CreateTempSubdirectory("keep-awake-");

        try
        {
            var sut = new SettingsStore(Path.Combine(folder.FullName, "settings.json"));

            // Act
            sut.SaveLocation(Location.Home);
            var actual = sut.LoadLocation();

            // Assert
            actual.Should().Be(Location.Home);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void SaveLocation_CreatesMissingFolder()
    {
        // Arrange
        var folder = Directory.CreateTempSubdirectory("keep-awake-");

        try
        {
            var path = Path.Combine(folder.FullName, "nested", "settings.json");
            var sut = new SettingsStore(path);

            // Act
            sut.SaveLocation(Location.Home);

            // Assert
            File.Exists(path).Should().BeTrue();
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void DefaultPath_IsUnderLocalAppDataAtcSoft()
    {
        // Act
        var actual = SettingsStore.DefaultPath;

        // Assert
        actual.Should().Be(
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AtcSoft",
                "AtcSoft.Keep.Awake",
                "settings.json"));
    }
}