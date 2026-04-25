using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;
using Microsoft.Data.Sqlite;

namespace InventoryApp.Infrastructure.Persistence.Repositories;

public class SqliteInventoryItemRepository(ISqliteConnectionFactory connectionFactory) : IInventoryItemRepository
{
    public async Task<InventoryItem?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, UserId, Name, Description, Quantity, Price, CreatedAt, UpdatedAt
            FROM InventoryItems WHERE Id = @Id AND UserId = @UserId LIMIT 1;
            """;
        cmd.Parameters.AddWithValue("@Id", id.ToString());
        cmd.Parameters.AddWithValue("@UserId", userId.ToString());

        using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? MapToItem(reader) : null;
    }

    public async Task<IReadOnlyList<InventoryItem>> GetAllByUserAsync(Guid userId, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, UserId, Name, Description, Quantity, Price, CreatedAt, UpdatedAt
            FROM InventoryItems WHERE UserId = @UserId ORDER BY CreatedAt DESC;
            """;
        cmd.Parameters.AddWithValue("@UserId", userId.ToString());

        using var reader = await cmd.ExecuteReaderAsync(ct);
        var items = new List<InventoryItem>();
        while (await reader.ReadAsync(ct))
            items.Add(MapToItem(reader));

        return items;
    }

    public async Task AddAsync(InventoryItem item, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO InventoryItems (Id, UserId, Name, Description, Quantity, Price, CreatedAt, UpdatedAt)
            VALUES (@Id, @UserId, @Name, @Description, @Quantity, @Price, @CreatedAt, @UpdatedAt);
            """;
        BindItemParameters(cmd, item);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task UpdateAsync(InventoryItem item, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            UPDATE InventoryItems
            SET Name = @Name, Description = @Description, Quantity = @Quantity,
                Price = @Price, UpdatedAt = @UpdatedAt
            WHERE Id = @Id AND UserId = @UserId;
            """;
        BindItemParameters(cmd, item);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM InventoryItems WHERE Id = @Id AND UserId = @UserId;";
        cmd.Parameters.AddWithValue("@Id", id.ToString());
        cmd.Parameters.AddWithValue("@UserId", userId.ToString());
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static void BindItemParameters(Microsoft.Data.Sqlite.SqliteCommand cmd, InventoryItem item)
    {
        cmd.Parameters.AddWithValue("@Id", item.Id.ToString());
        cmd.Parameters.AddWithValue("@UserId", item.UserId.ToString());
        cmd.Parameters.AddWithValue("@Name", item.Name);
        cmd.Parameters.AddWithValue("@Description", item.Description);
        cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
        cmd.Parameters.AddWithValue("@Price", (double)item.Price);
        cmd.Parameters.AddWithValue("@CreatedAt", item.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("@UpdatedAt", item.UpdatedAt.ToString("O"));
    }

    private static InventoryItem MapToItem(SqliteDataReader reader) =>
        InventoryItem.Reconstitute(
            Guid.Parse(reader.GetString(0)),
            Guid.Parse(reader.GetString(1)),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetInt32(4),
            (decimal)reader.GetDouble(5),
            DateTime.Parse(reader.GetString(6)),
            DateTime.Parse(reader.GetString(7)));
}
