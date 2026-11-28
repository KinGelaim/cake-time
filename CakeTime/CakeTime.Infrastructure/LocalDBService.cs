using CakeTime.Domain;
using SQLite;
using SQLitePCL;

namespace CakeTime.Infrastructure;

public sealed class LocalDBService
{
    private const string DB_NAME = "cake_time_db.db3";

    private readonly Task _initTask;

    public SQLiteAsyncConnection Connection { get; }

    public LocalDBService(string dataDirectory)
    {
        Batteries_V2.Init();

        Directory.CreateDirectory(dataDirectory);
        var dbFullPath = Path.Combine(dataDirectory, DB_NAME);

        Connection = new SQLiteAsyncConnection(
            dbFullPath,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);

        _initTask = InitializeAsync();
    }

    public Task EnsureInitialized() => _initTask;

    private async Task InitializeAsync()
    {
        await Connection.CreateTableAsync<EventData>();
        await MigrateSchemaAsync();
    }

    private async Task MigrateSchemaAsync()
    {
        // Миграция БД, созданной старой (MAUI) версией:
        // там отсутствовали колонки type и avatar.
        var columns = await Connection.GetTableInfoAsync("events");
        var names = columns
            .Select(c => c.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (!names.Contains("type"))
        {
            await Connection.ExecuteAsync(
                "ALTER TABLE events ADD COLUMN type TEXT NOT NULL DEFAULT 'birthday'");
        }

        if (!names.Contains("avatar"))
        {
            await Connection.ExecuteAsync(
                "ALTER TABLE events ADD COLUMN avatar TEXT");
        }
    }
}
