using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Core.Models;
using PromptNotesManager.Data.SQLite;

namespace PromptNotesManager.Data.Repositories;

public sealed class TagRepository : ITagRepository
{
    private readonly ISqliteConnectionFactory _factory;

    public TagRepository(ISqliteConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IReadOnlyList<Tag>> GetAllAsync(CancellationToken ct = default)
    {
        var list = new List<Tag>();
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name FROM Tags ORDER BY Name;";
        await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
            list.Add(new Tag { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        return list;
    }

    public async Task<IReadOnlyList<Tag>> GetForPromptAsync(int promptId, CancellationToken ct = default)
    {
        var list = new List<Tag>();
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            "SELECT t.Id, t.Name FROM Tags t " +
            "INNER JOIN PromptTags pt ON pt.TagId = t.Id " +
            "WHERE pt.PromptId = $id ORDER BY t.Name;";
        cmd.Parameters.AddWithValue("$id", promptId);
        await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
            list.Add(new Tag { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        return list;
    }

    public async Task<int> GetOrCreateAsync(string name, CancellationToken ct = default)
    {
        var trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length == 0) throw new ArgumentException("Tag name cannot be empty.", nameof(name));

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);

        await using (var select = conn.CreateCommand())
        {
            select.CommandText = "SELECT Id FROM Tags WHERE Name = $name COLLATE NOCASE;";
            select.Parameters.AddWithValue("$name", trimmed);
            var existing = await select.ExecuteScalarAsync(ct).ConfigureAwait(false);
            if (existing is not null and not DBNull)
                return Convert.ToInt32(existing);
        }

        await using var insert = conn.CreateCommand();
        insert.CommandText = "INSERT INTO Tags (Name) VALUES ($name); SELECT last_insert_rowid();";
        insert.Parameters.AddWithValue("$name", trimmed);
        var id = await insert.ExecuteScalarAsync(ct).ConfigureAwait(false);
        return Convert.ToInt32(id);
    }
}
