namespace AtcSoft.Keep.Awake;

/// <summary>
/// Remembers the user's At Home / At Office choice between runs.
/// </summary>
public sealed class SettingsStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly string path;

    public SettingsStore(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        this.path = path;
    }

    public static string DefaultPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AtcSoft",
        "AtcSoft.Keep.Awake",
        "settings.json");

    /// <summary>
    /// Loads the saved location.
    /// </summary>
    /// <returns>The saved location, or <see cref="Location.Office"/> (the safer choice) when nothing usable is saved.</returns>
    public Location LoadLocation()
    {
        try
        {
            var json = File.ReadAllText(path);
            var settings = JsonSerializer.Deserialize<Settings>(json, SerializerOptions);

            // Only a defined value counts: JsonStringEnumConverter also accepts numbers such as 2 or "7".
            return settings?.Location is { } location && Enum.IsDefined(location)
                ? location
                : Location.Office;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return Location.Office;
        }
    }

    public void SaveLocation(Location location)
    {
        var folder = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        var json = JsonSerializer.Serialize(new Settings(location), SerializerOptions);
        File.WriteAllText(path, json);
    }

    private sealed record Settings(Location? Location);
}