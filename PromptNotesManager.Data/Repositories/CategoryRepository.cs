using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Core.Models;
using PromptNotesManager.Data.SQLite;

namespace PromptNotesManager.Data.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly ISqliteConnectionFactory _factory;

    public CategoryRepository(ISqliteConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default)
    {
        var list = new List<Category>();
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            "SELECT Id, NameAr, NameEn, IconKey, SortOrder FROM Categories ORDER BY SortOrder, Id;";
        await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
            list.Add(Map(reader));
        return list;
    }

    public async Task<Category?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            "SELECT Id, NameAr, NameEn, IconKey, SortOrder FROM Categories WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        return await reader.ReadAsync(ct).ConfigureAwait(false) ? Map(reader) : null;
    }

    private static Category Map(Microsoft.Data.Sqlite.SqliteDataReader r) => new()
    {
        Id        = r.GetInt32(0),
        NameAr    = r.GetString(1),
        NameEn    = r.GetString(2),
        IconKey   = r.IsDBNull(3) ? null : r.GetString(3),
        SortOrder = r.GetInt32(4)
    };
}
