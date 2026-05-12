using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using PromptNotesManager.Core.Helpers;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Core.Models;
using PromptNotesManager.Data.SQLite;

namespace PromptNotesManager.Services;

public sealed class DataExchangeService : IDataExchangeService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly IPromptRepository _prompts;
    private readonly ICategoryRepository _categories;

    public DataExchangeService(IPromptRepository prompts, ICategoryRepository categories)
    {
        _prompts = prompts;
        _categories = categories;
    }

    public async Task<int> ExportPromptsAsync(string filePath, CancellationToken ct = default)
    {
        var prompts = await _prompts.GetAllAsync(includeDeleted: false, ct).ConfigureAwait(false);
        var payload = new ExportPayload
        {
            Version = 1,
            ExportedAt = AppClock.UtcNow,
            Prompts = prompts.Select(p => new ExportedPrompt
            {
                Title       = p.Title,
                Body        = p.Body,
                CategoryAr  = p.Category?.NameAr,
                CategoryEn  = p.Category?.NameEn,
                ColorKey    = p.ColorKey,
                IsFavorite  = p.IsFavorite,
                IsPinned    = p.IsPinned,
                CreatedAt   = p.CreatedAt,
                UpdatedAt   = p.UpdatedAt,
                LastUsedAt  = p.LastUsedAt,
                UseCount    = p.UseCount,
                Tags        = p.Tags.Select(t => t.Name).ToList()
            }).ToList()
        };

        var json = JsonSerializer.Serialize(payload, JsonOptions);
        await File.WriteAllTextAsync(filePath, json, ct).ConfigureAwait(false);
        return payload.Prompts.Count;
    }

    public async Task<int> ImportPromptsAsync(string filePath, CancellationToken ct = default)
    {
        var json = await File.ReadAllTextAsync(filePath, ct).ConfigureAwait(false);
        var payload = JsonSerializer.Deserialize<ExportPayload>(json, JsonOptions);
        if (payload is null) return 0;

        var existingCategories = await _categories.GetAllAsync(ct).ConfigureAwait(false);
        var existing = await _prompts.GetAllAsync(includeDeleted: true, ct).ConfigureAwait(false);
        var existingKeys = new HashSet<string>(
            existing.Select(p => DedupKey(p.Title, p.Body)),
            StringComparer.OrdinalIgnoreCase);

        var imported = 0;
        foreach (var item in payload.Prompts)
        {
            var key = DedupKey(item.Title, item.Body);
            if (existingKeys.Contains(key)) continue;

            int? categoryId = null;
            if (!string.IsNullOrWhiteSpace(item.CategoryEn))
            {
                categoryId = existingCategories
                    .FirstOrDefault(c => string.Equals(c.NameEn, item.CategoryEn, StringComparison.OrdinalIgnoreCase))?.Id;
            }
            if (categoryId is null && !string.IsNullOrWhiteSpace(item.CategoryAr))
            {
                categoryId = existingCategories
                    .FirstOrDefault(c => string.Equals(c.NameAr, item.CategoryAr, StringComparison.Ordinal))?.Id;
            }

            var prompt = new Prompt
            {
                Title       = item.Title,
                Body        = item.Body,
                CategoryId  = categoryId,
                ColorKey    = string.IsNullOrWhiteSpace(item.ColorKey) ? "yellow" : item.ColorKey,
                IsFavorite  = item.IsFavorite,
                IsPinned    = item.IsPinned,
                LastUsedAt  = item.LastUsedAt,
                UseCount    = item.UseCount
            };

            await _prompts.AddAsync(prompt, item.Tags, ct).ConfigureAwait(false);
            existingKeys.Add(key);
            imported++;
        }
        return imported;
    }

    public Task BackupDatabaseAsync(string targetPath, CancellationToken ct = default)
    {
        var src = AppDataPaths.DatabaseFile;
        if (!File.Exists(src))
            throw new FileNotFoundException("Database not found.", src);

        var dir = System.IO.Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        File.Copy(src, targetPath, overwrite: true);
        return Task.CompletedTask;
    }

    private static string DedupKey(string title, string body) =>
        (title?.Trim() ?? string.Empty) + "" + (body?.Trim() ?? string.Empty);

    private sealed class ExportPayload
    {
        public int Version { get; set; } = 1;
        public DateTime ExportedAt { get; set; }
        public List<ExportedPrompt> Prompts { get; set; } = new();
    }

    private sealed class ExportedPrompt
    {
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string? CategoryAr { get; set; }
        public string? CategoryEn { get; set; }
        public string ColorKey { get; set; } = "yellow";
        public bool IsFavorite { get; set; }
        public bool IsPinned { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? LastUsedAt { get; set; }
        public int UseCount { get; set; }
        public List<string> Tags { get; set; } = new();
    }
}
