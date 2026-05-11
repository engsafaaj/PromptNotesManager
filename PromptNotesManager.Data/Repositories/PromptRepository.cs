using System.Globalization;
using System.Text;
using Microsoft.Data.Sqlite;
using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Helpers;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.Core.Models;
using PromptNotesManager.Data.SQLite;

namespace PromptNotesManager.Data.Repositories;

public sealed class PromptRepository : IPromptRepository
{
    private const string TagSeparator = ""; // ASCII Unit Separator — never appears in tag input.

    private readonly ISqliteConnectionFactory _factory;

    public PromptRepository(ISqliteConnectionFactory factory)
    {
        _factory = factory;
    }

    public Task<IReadOnlyList<Prompt>> GetAllAsync(bool includeDeleted = false, CancellationToken ct = default) =>
        SearchInternalAsync(query: null, categoryId: null, filter: PromptFilterMode.All, includeDeleted, ct);

    public async Task<Prompt?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = BaseSelect + " WHERE p.Id = $id GROUP BY p.Id;";
        cmd.Parameters.AddWithValue("$id", id);
        await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        return await reader.ReadAsync(ct).ConfigureAwait(false) ? Map(reader) : null;
    }

    public Task<IReadOnlyList<Prompt>> SearchAsync(string? query, int? categoryId, PromptFilterMode filter, CancellationToken ct = default) =>
        SearchInternalAsync(query, categoryId, filter, includeDeleted: false, ct);

    public async Task<int> AddAsync(Prompt prompt, IEnumerable<string>? tagNames = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(prompt);
        var now = AppClock.UtcNow;
        prompt.CreatedAt = now;
        prompt.UpdatedAt = now;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct).ConfigureAwait(false);

        await using var insert = conn.CreateCommand();
        insert.Transaction = tx;
        insert.CommandText =
            "INSERT INTO Prompts (Title, Body, CategoryId, ColorKey, IsFavorite, IsPinned, " +
            "CreatedAt, UpdatedAt, LastUsedAt, UseCount, IsDeleted) " +
            "VALUES ($title, $body, $cat, $color, $fav, $pin, $created, $updated, $used, $count, 0); " +
            "SELECT last_insert_rowid();";
        BindCommon(insert, prompt);

        var newId = Convert.ToInt32(await insert.ExecuteScalarAsync(ct).ConfigureAwait(false));
        prompt.Id = newId;

        await ReplaceTagsAsync(conn, tx, newId, tagNames, ct).ConfigureAwait(false);

        await tx.CommitAsync(ct).ConfigureAwait(false);
        return newId;
    }

    public async Task UpdateAsync(Prompt prompt, IEnumerable<string>? tagNames = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(prompt);
        prompt.UpdatedAt = AppClock.UtcNow;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct).ConfigureAwait(false);

        await using var update = conn.CreateCommand();
        update.Transaction = tx;
        update.CommandText =
            "UPDATE Prompts SET Title = $title, Body = $body, CategoryId = $cat, ColorKey = $color, " +
            "IsFavorite = $fav, IsPinned = $pin, CreatedAt = $created, UpdatedAt = $updated, " +
            "LastUsedAt = $used, UseCount = $count " +
            "WHERE Id = $id;";
        BindCommon(update, prompt);
        update.Parameters.AddWithValue("$id", prompt.Id);
        await update.ExecuteNonQueryAsync(ct).ConfigureAwait(false);

        if (tagNames is not null)
            await ReplaceTagsAsync(conn, tx, prompt.Id, tagNames, ct).ConfigureAwait(false);

        await tx.CommitAsync(ct).ConfigureAwait(false);
    }

    public async Task SoftDeleteAsync(int id, CancellationToken ct = default)
    {
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Prompts SET IsDeleted = 1, UpdatedAt = $now WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id",  id);
        cmd.Parameters.AddWithValue("$now", AppClock.ToIso8601(AppClock.UtcNow));
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public async Task SetFavoriteAsync(int id, bool isFavorite, CancellationToken ct = default)
    {
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Prompts SET IsFavorite = $val, UpdatedAt = $now WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$val", isFavorite ? 1 : 0);
        cmd.Parameters.AddWithValue("$now", AppClock.ToIso8601(AppClock.UtcNow));
        cmd.Parameters.AddWithValue("$id",  id);
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public async Task SetPinnedAsync(int id, bool isPinned, CancellationToken ct = default)
    {
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Prompts SET IsPinned = $val, UpdatedAt = $now WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$val", isPinned ? 1 : 0);
        cmd.Parameters.AddWithValue("$now", AppClock.ToIso8601(AppClock.UtcNow));
        cmd.Parameters.AddWithValue("$id",  id);
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public async Task RegisterUsageAsync(int id, CancellationToken ct = default)
    {
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            "UPDATE Prompts SET UseCount = UseCount + 1, LastUsedAt = $now WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$now", AppClock.ToIso8601(AppClock.UtcNow));
        cmd.Parameters.AddWithValue("$id",  id);
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<Prompt>> SearchInternalAsync(
        string? query, int? categoryId, PromptFilterMode filter, bool includeDeleted, CancellationToken ct)
    {
        var sql = new StringBuilder(BaseSelect);
        var where = new List<string>();
        var parameters = new List<(string Name, object Value)>();

        if (!includeDeleted)
            where.Add("p.IsDeleted = 0");

        switch (filter)
        {
            case PromptFilterMode.Pinned:
                where.Add("p.IsPinned = 1");
                break;
            case PromptFilterMode.Favorite:
                where.Add("p.IsFavorite = 1");
                break;
            case PromptFilterMode.RecentlyUsed:
                where.Add("p.LastUsedAt IS NOT NULL");
                break;
        }

        if (categoryId is int catId)
        {
            where.Add("p.CategoryId = $catId");
            parameters.Add(("$catId", catId));
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            // Match against Title, Body, or any joined tag name.
            where.Add("(p.Title LIKE $q OR p.Body LIKE $q OR EXISTS (" +
                      "SELECT 1 FROM PromptTags pt2 INNER JOIN Tags t2 ON t2.Id = pt2.TagId " +
                      "WHERE pt2.PromptId = p.Id AND t2.Name LIKE $q))");
            parameters.Add(("$q", "%" + query.Trim() + "%"));
        }

        if (where.Count > 0)
        {
            sql.Append(" WHERE ");
            sql.Append(string.Join(" AND ", where));
        }

        sql.Append(" GROUP BY p.Id ");
        sql.Append(filter == PromptFilterMode.RecentlyUsed
            ? "ORDER BY p.LastUsedAt DESC, p.UpdatedAt DESC"
            : "ORDER BY p.IsPinned DESC, p.UpdatedAt DESC");
        sql.Append(';');

        var list = new List<Prompt>();
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql.ToString();
        foreach (var (n, v) in parameters)
            cmd.Parameters.AddWithValue(n, v);

        await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
            list.Add(Map(reader));

        return list;
    }

    private async Task ReplaceTagsAsync(SqliteConnection conn, SqliteTransaction tx, int promptId, IEnumerable<string>? tagNames, CancellationToken ct)
    {
        await using (var delete = conn.CreateCommand())
        {
            delete.Transaction = tx;
            delete.CommandText = "DELETE FROM PromptTags WHERE PromptId = $id;";
            delete.Parameters.AddWithValue("$id", promptId);
            await delete.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        if (tagNames is null) return;

        foreach (var raw in tagNames)
        {
            var name = raw?.Trim();
            if (string.IsNullOrEmpty(name)) continue;

            int tagId;
            await using (var find = conn.CreateCommand())
            {
                find.Transaction = tx;
                find.CommandText = "SELECT Id FROM Tags WHERE Name = $name COLLATE NOCASE;";
                find.Parameters.AddWithValue("$name", name);
                var existing = await find.ExecuteScalarAsync(ct).ConfigureAwait(false);
                if (existing is not null and not DBNull)
                {
                    tagId = Convert.ToInt32(existing);
                }
                else
                {
                    await using var insertTag = conn.CreateCommand();
                    insertTag.Transaction = tx;
                    insertTag.CommandText = "INSERT INTO Tags (Name) VALUES ($name); SELECT last_insert_rowid();";
                    insertTag.Parameters.AddWithValue("$name", name);
                    tagId = Convert.ToInt32(await insertTag.ExecuteScalarAsync(ct).ConfigureAwait(false));
                }
            }

            await using var link = conn.CreateCommand();
            link.Transaction = tx;
            link.CommandText =
                "INSERT OR IGNORE INTO PromptTags (PromptId, TagId) VALUES ($p, $t);";
            link.Parameters.AddWithValue("$p", promptId);
            link.Parameters.AddWithValue("$t", tagId);
            await link.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }
    }

    private static void BindCommon(SqliteCommand cmd, Prompt p)
    {
        cmd.Parameters.AddWithValue("$title",   p.Title);
        cmd.Parameters.AddWithValue("$body",    p.Body);
        cmd.Parameters.AddWithValue("$cat",     (object?)p.CategoryId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$color",   p.ColorKey);
        cmd.Parameters.AddWithValue("$fav",     p.IsFavorite ? 1 : 0);
        cmd.Parameters.AddWithValue("$pin",     p.IsPinned ? 1 : 0);
        cmd.Parameters.AddWithValue("$created", AppClock.ToIso8601(p.CreatedAt));
        cmd.Parameters.AddWithValue("$updated", AppClock.ToIso8601(p.UpdatedAt));
        cmd.Parameters.AddWithValue("$used",
            p.LastUsedAt.HasValue ? AppClock.ToIso8601(p.LastUsedAt.Value) : (object)DBNull.Value);
        cmd.Parameters.AddWithValue("$count",   p.UseCount);
    }

    private const string BaseSelect =
        "SELECT p.Id, p.Title, p.Body, p.CategoryId, p.ColorKey, p.IsFavorite, p.IsPinned, " +
        "p.CreatedAt, p.UpdatedAt, p.LastUsedAt, p.UseCount, p.IsDeleted, " +
        "c.NameAr AS CatAr, c.NameEn AS CatEn, c.IconKey AS CatIcon, c.SortOrder AS CatSort, " +
        "GROUP_CONCAT(t.Name, '" + TagSeparator + "') AS TagNames " +
        "FROM Prompts p " +
        "LEFT JOIN Categories c ON c.Id = p.CategoryId " +
        "LEFT JOIN PromptTags pt ON pt.PromptId = p.Id " +
        "LEFT JOIN Tags t ON t.Id = pt.TagId";

    private static Prompt Map(SqliteDataReader r)
    {
        var p = new Prompt
        {
            Id          = r.GetInt32(0),
            Title       = r.GetString(1),
            Body        = r.GetString(2),
            CategoryId  = r.IsDBNull(3) ? null : r.GetInt32(3),
            ColorKey    = r.GetString(4),
            IsFavorite  = r.GetInt32(5) != 0,
            IsPinned    = r.GetInt32(6) != 0,
            CreatedAt   = ParseDate(r.GetString(7)),
            UpdatedAt   = ParseDate(r.GetString(8)),
            LastUsedAt  = r.IsDBNull(9) ? null : ParseDate(r.GetString(9)),
            UseCount    = r.GetInt32(10),
            IsDeleted   = r.GetInt32(11) != 0
        };

        if (!r.IsDBNull(3))
        {
            p.Category = new Category
            {
                Id        = p.CategoryId!.Value,
                NameAr    = r.IsDBNull(12) ? string.Empty : r.GetString(12),
                NameEn    = r.IsDBNull(13) ? string.Empty : r.GetString(13),
                IconKey   = r.IsDBNull(14) ? null : r.GetString(14),
                SortOrder = r.IsDBNull(15) ? 0 : r.GetInt32(15)
            };
        }

        if (!r.IsDBNull(16))
        {
            var raw = r.GetString(16);
            foreach (var name in raw.Split(TagSeparator, StringSplitOptions.RemoveEmptyEntries))
                p.Tags.Add(new Tag { Name = name });
        }

        return p;
    }

    private static DateTime ParseDate(string value) =>
        AppClock.FromIso8601(value) ?? DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
}
