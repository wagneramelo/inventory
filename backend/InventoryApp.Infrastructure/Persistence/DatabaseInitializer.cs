namespace InventoryApp.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static void Initialize(ISqliteConnectionFactory connectionFactory)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();

        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Users (
                Id          TEXT NOT NULL PRIMARY KEY,
                Name        TEXT NOT NULL,
                Email       TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                CreatedAt   TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS InventoryItems (
                Id          TEXT NOT NULL PRIMARY KEY,
                UserId      TEXT NOT NULL,
                Name        TEXT NOT NULL,
                Description TEXT NOT NULL DEFAULT '',
                Quantity    INTEGER NOT NULL DEFAULT 0,
                Price       REAL NOT NULL DEFAULT 0.0,
                CreatedAt   TEXT NOT NULL,
                UpdatedAt   TEXT NOT NULL,
                FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS IX_InventoryItems_UserId ON InventoryItems(UserId);
            """;

        cmd.ExecuteNonQuery();
    }

    public static void Seed(ISqliteConnectionFactory connectionFactory)
    {
        using var connection = connectionFactory.CreateConnection();

        using var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Email = 'admin@admin.com'";
        if ((long)checkCmd.ExecuteScalar()! > 0) return;

        var userId = Guid.NewGuid().ToString();
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("admin@123", workFactor: 12);
        var now = DateTime.UtcNow.ToString("O");

        using var userCmd = connection.CreateCommand();
        userCmd.CommandText = """
            INSERT INTO Users (Id, Name, Email, PasswordHash, CreatedAt)
            VALUES (@Id, @Name, @Email, @PasswordHash, @CreatedAt)
            """;
        userCmd.Parameters.AddWithValue("@Id", userId);
        userCmd.Parameters.AddWithValue("@Name", "Admin");
        userCmd.Parameters.AddWithValue("@Email", "admin@admin.com");
        userCmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
        userCmd.Parameters.AddWithValue("@CreatedAt", now);
        userCmd.ExecuteNonQuery();

        (string Name, string Description, int Quantity, double Price)[] items =
        [
            ("Laptop Pro 15\"",            "High-performance laptop with 32 GB RAM and 1 TB SSD",           12, 1499.99),
            ("USB-C Hub",                  "7-in-1 hub with HDMI, USB 3.0, SD card reader, and PD charging", 45,   49.99),
            ("Wireless Mouse",             "Ergonomic wireless mouse with 12-month battery life",            80,   29.99),
            ("Mechanical Keyboard",        "Compact TKL keyboard with tactile blue switches",                30,   89.99),
            ("Monitor Stand",              "Adjustable aluminium stand with integrated USB hub",             25,   59.99),
            ("Noise-Cancelling Headphones","Over-ear headphones with 30 h battery and active ANC",          18,  199.99),
            ("Webcam HD 1080p",            "Wide-angle full-HD webcam with built-in microphone",            22,   74.99),
            ("Ergonomic Chair",            "Fully adjustable office chair with lumbar support",              5,  349.99),
        ];

        foreach (var item in items)
        {
            using var itemCmd = connection.CreateCommand();
            itemCmd.CommandText = """
                INSERT INTO InventoryItems (Id, UserId, Name, Description, Quantity, Price, CreatedAt, UpdatedAt)
                VALUES (@Id, @UserId, @Name, @Description, @Quantity, @Price, @CreatedAt, @UpdatedAt)
                """;
            itemCmd.Parameters.AddWithValue("@Id", Guid.NewGuid().ToString());
            itemCmd.Parameters.AddWithValue("@UserId", userId);
            itemCmd.Parameters.AddWithValue("@Name", item.Name);
            itemCmd.Parameters.AddWithValue("@Description", item.Description);
            itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
            itemCmd.Parameters.AddWithValue("@Price", item.Price);
            itemCmd.Parameters.AddWithValue("@CreatedAt", now);
            itemCmd.Parameters.AddWithValue("@UpdatedAt", now);
            itemCmd.ExecuteNonQuery();
        }
    }
}
