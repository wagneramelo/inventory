namespace InventoryApp.Application.UseCases.Inventory.CreateItem;

public record CreateInventoryItemCommand(
    Guid UserId,
    string Name,
    string Description,
    int Quantity,
    decimal Price);
