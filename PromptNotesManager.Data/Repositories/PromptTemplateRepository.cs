using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Core.Models;
using PromptNotesManager.Data.SQLite;

namespace PromptNotesManager.Data.Repositories;

public sealed class PromptTemplateRepository : IPromptTemplateRepository
{
    private readonly ISqliteConnectionFactory _factory;

    public PromptTemplateRepository(ISqliteConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IReadOnlyList<PromptTemplate>> GetAllAsync(CancellationToken ct = default)
    {
        var list = new List<PromptTemplate>();
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            "SELECT Id, TitleAr, TitleEn, BodyAr, BodyEn, CategoryKey, SortOrder " +
            "FROM PromptTemplates ORDER BY SortOrder, Id;";
        await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
        {
            list.Add(new PromptTemplate
            {
                Id          = reader.GetInt32(0),
                TitleAr     = reader.GetString(1),
                TitleEn     = reader.GetString(2),
                BodyAr      = reader.GetString(3),
                BodyEn      = reader.GetString(4),
                CategoryKey = reader.IsDBNull(5) ? null : reader.GetString(5),
                SortOrder   = reader.GetInt32(6)
            });
        }
        return list;
    }
}
