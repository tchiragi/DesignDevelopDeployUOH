using System.Text.Json;

namespace PSMS;

public sealed class JsonDataStore
{
    private readonly string _path;
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public JsonDataStore(string? path = null) =>
        _path = path ?? Path.Combine(AppContext.BaseDirectory, "data", "psms-data.json");

    public AppData Load()
    {
        if (!File.Exists(_path)) return new AppData();
        var json = File.ReadAllText(_path);
        return JsonSerializer.Deserialize<AppData>(json, _options) ?? new AppData();
    }

    public void Save(AppData data)
    {
        var directory = Path.GetDirectoryName(_path);
        if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
        File.WriteAllText(_path, JsonSerializer.Serialize(data, _options));
    }
}
