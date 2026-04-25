using InventoryApp.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;

namespace InventoryApp.Infrastructure.Tests;

public abstract class SqliteTestBase : IDisposable
{
    private readonly SqliteConnection _keepAlive;
    protected readonly ISqliteConnectionFactory ConnectionFactory;

    protected SqliteTestBase()
    {
        // Unique name per test so each instance gets an isolated in-memory database
        var dbName = Guid.NewGuid().ToString("N");
        var connStr = $"Data Source={dbName};Mode=Memory;Cache=Shared";

        _keepAlive = new SqliteConnection(connStr);
        _keepAlive.Open();

        ConnectionFactory = new SqliteConnectionFactory(connStr);
        DatabaseInitializer.Initialize(ConnectionFactory);
    }

    public void Dispose() => _keepAlive.Dispose();
}
