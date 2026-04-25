namespace InventoryApp.Application.UseCases.Inventory.UpdateItem;

public record UpdateInventoryItemCommand(
    Guid ItemId,
    Guid UserId,
    string Name,
    string Description,
    int Quantity,
    decimal Price);
