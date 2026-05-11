using PromptNotesManager.Core.Models;

namespace PromptNotesManager.Core.Interfaces;

public interface ITagRepository
{
    Task<IReadOnlyList<Tag>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Tag>> GetForPromptAsync(int promptId, CancellationToken ct = default);
    Task<int> GetOrCreateAsync(string name, CancellationToken ct = default);
}
