using CakeTime.Domain;
using SQLite;

namespace CakeTime.Infrastructure;

internal sealed class LocalDBService
{
    private const string DB_NAME = "cake_time_db.db3";

    public SQLiteAsyncConnection Connection { get; }

    public LocalDBService(IStoragePathProvider storagePathProvider)
    {
        var dataDirectory = storagePathProvider.GetDataDirectory();
        Directory.CreateDirectory(dataDirectory);
        var dbFullPath = Path.Combine(dataDirectory, DB_NAME);
        Connection = new SQLiteAsyncConnection(
            dbFullPath,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        Connection.CreateTableAsync<EventData>();
    }
}
