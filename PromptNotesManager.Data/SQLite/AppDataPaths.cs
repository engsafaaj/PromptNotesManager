namespace PromptNotesManager.Data.SQLite;

public static class AppDataPaths
{
    private const string AppFolderName = "PromptNotesManager";
    public const string DatabaseFileName = "prompt_notes.db";

    public static string AppDataFolder
    {
        get
        {
            var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(roaming, AppFolderName);
        }
    }

    public static string DatabaseFile => Path.Combine(AppDataFolder, DatabaseFileName);

    public static void EnsureAppDataFolder()
    {
        Directory.CreateDirectory(AppDataFolder);
    }
}
