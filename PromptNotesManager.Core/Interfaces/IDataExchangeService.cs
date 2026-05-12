namespace PromptNotesManager.Core.Interfaces;

public interface IDataExchangeService
{
    Task<int> ExportPromptsAsync(string filePath, CancellationToken ct = default);
    Task<int> ImportPromptsAsync(string filePath, CancellationToken ct = default);
    Task BackupDatabaseAsync(string targetPath, CancellationToken ct = default);
}
