using Microsoft.Data.Sqlite;

namespace InventoryApp.Infrastructure.Persistence;

public class SqliteConnectionFactory(string connectionString) : ISqliteConnectionFactory
{
    public SqliteConnection CreateConnection()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }
}
