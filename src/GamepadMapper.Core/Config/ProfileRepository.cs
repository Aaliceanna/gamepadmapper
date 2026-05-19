using System.Text.Json;

namespace GamepadMapper.Core.Config;

/// <summary>配置文件 JSON 持久化管理</summary>
public sealed class ProfileRepository
{
    private static readonly JsonSerializerOptions _opts = new()
    {
        WriteIndented          = true,
        PropertyNameCaseInsensitive = true,
        Converters             = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    private readonly string _configDir;

    public ProfileRepository(string? configDir = null)
    {
        _configDir = configDir
            ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "GamepadMapper", "profiles");
        Directory.CreateDirectory(_configDir);
    }

    public IEnumerable<string> ListProfiles()
        => Directory.GetFiles(_configDir, "*.json")
                    .Select(Path.GetFileNameWithoutExtension)
                    .Where(n => n != null)!;

    public Mapping.MappingProfile? Load(string name)
    {
        var path = GetPath(name);
        if (!File.Exists(path)) return null;
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Mapping.MappingProfile>(json, _opts);
    }

    public void Save(Mapping.MappingProfile profile)
    {
        var json = JsonSerializer.Serialize(profile, _opts);
        File.WriteAllText(GetPath(profile.Name), json);
    }

    public void Delete(string name)
    {
        var path = GetPath(name);
        if (File.Exists(path)) File.Delete(path);
    }

    private string GetPath(string name)
        => Path.Combine(_configDir, $"{SanitizeName(name)}.json");

    private static string SanitizeName(string name)
        => string.Concat(name.Select(c =>
            Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
}
