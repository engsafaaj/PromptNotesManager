using Microsoft.Data.Sqlite;

namespace PromptNotesManager.Data.SQLite;

public interface ISqliteConnectionFactory
{
    SqliteConnection Create();
}

public sealed class SqliteConnectionFactory : ISqliteConnectionFactory
{
    private readonly string _connectionString;

    public SqliteConnectionFactory(string? databasePath = null)
    {
        AppDataPaths.EnsureAppDataFolder();
        var path = databasePath ?? AppDataPaths.DatabaseFile;
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true,
            Pooling = true
        }.ToString();
    }

    public SqliteConnection Create() => new(_connectionString);
}
