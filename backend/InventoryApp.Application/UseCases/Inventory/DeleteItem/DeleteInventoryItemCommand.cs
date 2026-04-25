namespace InventoryApp.Application.UseCases.Inventory.DeleteItem;

public record DeleteInventoryItemCommand(Guid ItemId, Guid UserId);
