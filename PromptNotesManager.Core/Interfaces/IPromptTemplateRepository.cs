using PromptNotesManager.Core.Models;

namespace PromptNotesManager.Core.Interfaces;

public interface IPromptTemplateRepository
{
    Task<IReadOnlyList<PromptTemplate>> GetAllAsync(CancellationToken ct = default);
}
