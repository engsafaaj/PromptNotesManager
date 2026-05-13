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

    public async Task<Category> GetOrCreateAsync(string name, CancellationToken ct = default)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(trimmed))
            throw new ArgumentException("Category name cannot be empty.", nameof(name));

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);

        // Case-insensitive match against either localised name.
        await using (var find = conn.CreateCommand())
        {
            find.CommandText =
                "SELECT Id, NameAr, NameEn, IconKey, SortOrder FROM Categories " +
                "WHERE NameAr = $n COLLATE NOCASE OR NameEn = $n COLLATE NOCASE LIMIT 1;";
            find.Parameters.AddWithValue("$n", trimmed);
            await using var rdr = await find.ExecuteReaderAsync(ct).ConfigureAwait(false);
            if (await rdr.ReadAsync(ct).ConfigureAwait(false)) return Map(rdr);
        }

        await using var insert = conn.CreateCommand();
        insert.CommandText =
            "INSERT INTO Categories (NameAr, NameEn, IconKey, SortOrder) " +
            "VALUES ($ar, $en, NULL, (SELECT COALESCE(MAX(SortOrder), 0) + 1 FROM Categories));" +
            "SELECT last_insert_rowid();";
        insert.Parameters.AddWithValue("$ar", trimmed);
        insert.Parameters.AddWithValue("$en", trimmed);
        var idObj = await insert.ExecuteScalarAsync(ct).ConfigureAwait(false);
        var id = idObj is long l ? (int)l : Convert.ToInt32(idObj);
        return new Category
        {
            Id = id,
            NameAr = trimmed,
            NameEn = trimmed,
            SortOrder = 0
        };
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
