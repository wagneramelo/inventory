using InventoryApp.Domain.Common;

namespace InventoryApp.Domain.Entities;

public sealed class InventoryItem
{
    private InventoryItem() { }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal Price { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static Result<InventoryItem> Create(
        Guid userId, string name, string description,
        int quantity, decimal price)
    {
        var validationResult = Validate(name, quantity, price);
        if (validationResult != null)
            return Result<InventoryItem>.Failure(validationResult);

        var now = DateTime.UtcNow;
        var item = new InventoryItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Quantity = quantity,
            Price = price,
            CreatedAt = now,
            UpdatedAt = now
        };

        return Result<InventoryItem>.Success(item);
    }

    public Result Update(string name, string description, int quantity, decimal price)
    {
        var validationResult = Validate(name, quantity, price);
        if (validationResult != null)
            return Result.Failure(validationResult);

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Quantity = quantity;
        Price = price;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success();
    }

    public static InventoryItem Reconstitute(
        Guid id, Guid userId, string name, string description,
        int quantity, decimal price,
        DateTime createdAt, DateTime updatedAt)
    {
        return new InventoryItem
        {
            Id = id,
            UserId = userId,
            Name = name,
            Description = description,
            Quantity = quantity,
            Price = price,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };
    }

    private static string? Validate(string name, int quantity, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Name is required.";

        if (name.Length > 200)
            return "Name must not exceed 200 characters.";

        if (quantity < 0)
            return "Quantity cannot be negative.";

        if (price < 0)
            return "Price cannot be negative.";

        return null;
    }
}
