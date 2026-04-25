using Microsoft.Data.Sqlite;

namespace InventoryApp.Infrastructure.Persistence;

public interface ISqliteConnectionFactory
{
    SqliteConnection CreateConnection();
}
