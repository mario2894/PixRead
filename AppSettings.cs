using System.Text.Json;

namespace PixRead;

/// <summary>User settings, stored in %AppData%\PixRead\settings.json.</summary>
internal sealed class AppSettings
{
    public Keys HotkeyModifiers { get; set; } = Keys.Control | Keys.Alt | Keys.Shift;
    public Keys HotkeyKey { get; set; } = Keys.O;

    /// <summary>OCR language tag such as "en-US" or "hr-HR". Null means the Windows default.</summary>
    public string? OcrLanguage { get; set; }

    public bool CopyToClipboard { get; set; } = true;

    private static string Folder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PixRead");

    private static string FilePath => Path.Combine(Folder, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
        }
        catch
        {
            // A damaged settings file should never stop the app from starting.
        }
        return new AppSettings();
    }

    public void Save()
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}
