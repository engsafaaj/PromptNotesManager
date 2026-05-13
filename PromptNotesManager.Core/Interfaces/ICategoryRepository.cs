using PromptNotesManager.Core.Models;

namespace PromptNotesManager.Core.Interfaces;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default);
    Task<Category?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Category> GetOrCreateAsync(string name, CancellationToken ct = default);
}
