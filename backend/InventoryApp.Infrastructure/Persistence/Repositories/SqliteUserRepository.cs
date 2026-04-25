using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;
using Microsoft.Data.Sqlite;

namespace InventoryApp.Infrastructure.Persistence.Repositories;

public class SqliteUserRepository(ISqliteConnectionFactory connectionFactory) : IUserRepository
{
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Email, PasswordHash, CreatedAt FROM Users WHERE Id = @Id LIMIT 1;";
        cmd.Parameters.AddWithValue("@Id", id.ToString());

        using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? MapToUser(reader) : null;
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Email, PasswordHash, CreatedAt FROM Users WHERE Email = @Email LIMIT 1;";
        cmd.Parameters.AddWithValue("@Email", email.ToLowerInvariant());

        using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? MapToUser(reader) : null;
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Email = @Email;";
        cmd.Parameters.AddWithValue("@Email", email.ToLowerInvariant());

        var count = (long)(await cmd.ExecuteScalarAsync(ct))!;
        return count > 0;
    }

    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Users (Id, Name, Email, PasswordHash, CreatedAt)
            VALUES (@Id, @Name, @Email, @PasswordHash, @CreatedAt);
            """;
        cmd.Parameters.AddWithValue("@Id", user.Id.ToString());
        cmd.Parameters.AddWithValue("@Name", user.Name);
        cmd.Parameters.AddWithValue("@Email", user.Email);
        cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
        cmd.Parameters.AddWithValue("@CreatedAt", user.CreatedAt.ToString("O"));

        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static User MapToUser(SqliteDataReader reader) =>
        User.Reconstitute(
            Guid.Parse(reader.GetString(0)),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            DateTime.Parse(reader.GetString(4)));
}
