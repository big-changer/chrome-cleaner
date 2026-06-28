using System.Text.Json;
using ChromeHistoryCleaner.Models;

namespace ChromeHistoryCleaner.Services;

public class ConfigService
{
    private static readonly string ConfigPath = Path.Combine(
        FileSystem.AppDataDirectory, "config.json");

    public AppConfig Load()
    {
        if (!File.Exists(ConfigPath))
            return new AppConfig();

        try
        {
            var json = File.ReadAllText(ConfigPath);
            return JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
        }
        catch
        {
            return new AppConfig();
        }
    }

    public void Save(AppConfig config)
    {
        var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ConfigPath, json);
    }
}
