using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Models;

namespace PromptNotesManager.Core.Interfaces;

public interface IPromptRepository
{
    Task<IReadOnlyList<Prompt>> GetAllAsync(bool includeDeleted = false, CancellationToken ct = default);
    Task<Prompt?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Prompt>> SearchAsync(string? query, int? categoryId, PromptFilterMode filter, CancellationToken ct = default);
    Task<int> AddAsync(Prompt prompt, IEnumerable<string>? tagNames = null, CancellationToken ct = default);
    Task UpdateAsync(Prompt prompt, IEnumerable<string>? tagNames = null, CancellationToken ct = default);
    Task SoftDeleteAsync(int id, CancellationToken ct = default);
    Task SetFavoriteAsync(int id, bool isFavorite, CancellationToken ct = default);
    Task SetPinnedAsync(int id, bool isPinned, CancellationToken ct = default);
    Task RegisterUsageAsync(int id, CancellationToken ct = default);
}
