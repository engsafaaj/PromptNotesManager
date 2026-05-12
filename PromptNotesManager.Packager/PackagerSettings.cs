using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PromptNotesManager.Packager;

public sealed class PackagerSettings
{
    public string Owner { get; set; } = "engsafaaj";
    public string Repository { get; set; } = "PromptNotesManager";
    public string Runtime { get; set; } = "win-x64";
    public string Configuration { get; set; } = "Release";
    public string Channel { get; set; } = "stable";
    public string PackageId { get; set; } = "PromptNotesManager";

    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private static string SettingsPath =>
        Path.Combine(AppContext.BaseDirectory, "packager-settings.json");

    public static PackagerSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<PackagerSettings>(json, Json) ?? new PackagerSettings();
            }
        }
        catch { /* fall through to defaults */ }
        return new PackagerSettings();
    }

    public void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(this, Json);
            File.WriteAllText(SettingsPath, json);
        }
        catch { /* non-fatal */ }
    }
}
