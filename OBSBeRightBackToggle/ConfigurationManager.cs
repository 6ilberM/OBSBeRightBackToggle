using System.Text.Json;

namespace OBSBeRightBackToggle;

public static class ConfigurationManager
{
    private static string ConfigurationPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

    // ReSharper disable once MemberCanBePrivate.Global
    public static void Save(ConnectionCredentials credentials)
    {
        string json = JsonSerializer.Serialize(credentials, new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(ConfigurationPath, json);
    }

    public static ConnectionCredentials Load()
    {
        if (!File.Exists((ConfigurationPath)))
        {
            var defaultCredentials = CreateDefault();
            return defaultCredentials;
        }

        var allText = File.ReadAllText(ConfigurationPath);

        return JsonSerializer.Deserialize<ConnectionCredentials>(allText) ?? throw new InvalidOperationException();
    }

    private static ConnectionCredentials CreateDefault()
    {
        var defaultCredentials = new ConnectionCredentials();

        Save(defaultCredentials);
        return defaultCredentials;
    }
}