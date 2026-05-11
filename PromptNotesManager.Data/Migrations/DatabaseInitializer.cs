using Microsoft.Data.Sqlite;
using PromptNotesManager.Data.SQLite;

namespace PromptNotesManager.Data.Migrations;

public sealed class DatabaseInitializer
{
    private readonly ISqliteConnectionFactory _factory;

    public DatabaseInitializer(ISqliteConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task EnsureCreatedAsync(CancellationToken ct = default)
    {
        await using var conn = _factory.Create();
        await conn.OpenAsync(ct).ConfigureAwait(false);

        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct).ConfigureAwait(false);

        foreach (var sql in CreateStatements)
            await ExecuteAsync(conn, tx, sql, ct).ConfigureAwait(false);

        await tx.CommitAsync(ct).ConfigureAwait(false);
    }

    private static async Task ExecuteAsync(SqliteConnection conn, SqliteTransaction tx, string sql, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    private static readonly string[] CreateStatements =
    {
        // Categories
        @"CREATE TABLE IF NOT EXISTS Categories (
            Id        INTEGER PRIMARY KEY AUTOINCREMENT,
            NameAr    TEXT NOT NULL,
            NameEn    TEXT NOT NULL,
            IconKey   TEXT NULL,
            SortOrder INTEGER NOT NULL DEFAULT 0
        );",

        // Prompts
        @"CREATE TABLE IF NOT EXISTS Prompts (
            Id          INTEGER PRIMARY KEY AUTOINCREMENT,
            Title       TEXT NOT NULL,
            Body        TEXT NOT NULL,
            CategoryId  INTEGER NULL REFERENCES Categories(Id) ON DELETE SET NULL,
            ColorKey    TEXT NOT NULL DEFAULT 'yellow',
            IsFavorite  INTEGER NOT NULL DEFAULT 0,
            IsPinned    INTEGER NOT NULL DEFAULT 0,
            CreatedAt   TEXT NOT NULL,
            UpdatedAt   TEXT NOT NULL,
            LastUsedAt  TEXT NULL,
            UseCount    INTEGER NOT NULL DEFAULT 0,
            IsDeleted   INTEGER NOT NULL DEFAULT 0
        );",

        @"CREATE INDEX IF NOT EXISTS IX_Prompts_CategoryId ON Prompts(CategoryId);",
        @"CREATE INDEX IF NOT EXISTS IX_Prompts_IsDeleted_IsPinned ON Prompts(IsDeleted, IsPinned);",
        @"CREATE INDEX IF NOT EXISTS IX_Prompts_LastUsedAt ON Prompts(LastUsedAt);",

        // Tags
        @"CREATE TABLE IF NOT EXISTS Tags (
            Id   INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL UNIQUE
        );",

        // PromptTags
        @"CREATE TABLE IF NOT EXISTS PromptTags (
            PromptId INTEGER NOT NULL REFERENCES Prompts(Id) ON DELETE CASCADE,
            TagId    INTEGER NOT NULL REFERENCES Tags(Id)    ON DELETE CASCADE,
            PRIMARY KEY (PromptId, TagId)
        );",

        @"CREATE INDEX IF NOT EXISTS IX_PromptTags_TagId ON PromptTags(TagId);",

        // Settings
        @"CREATE TABLE IF NOT EXISTS Settings (
            Key   TEXT PRIMARY KEY,
            Value TEXT NOT NULL
        );",

        // PromptTemplates
        @"CREATE TABLE IF NOT EXISTS PromptTemplates (
            Id          INTEGER PRIMARY KEY AUTOINCREMENT,
            TitleAr     TEXT NOT NULL,
            TitleEn     TEXT NOT NULL,
            BodyAr      TEXT NOT NULL,
            BodyEn      TEXT NOT NULL,
            CategoryKey TEXT NULL,
            SortOrder   INTEGER NOT NULL DEFAULT 0
        );"
    };
}
