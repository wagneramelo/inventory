namespace InventoryApp.Application.DTOs;

public record InventoryItemDto(
    Guid Id,
    string Name,
    string Description,
    int Quantity,
    decimal Price,
    DateTime CreatedAt,
    DateTime UpdatedAt);
