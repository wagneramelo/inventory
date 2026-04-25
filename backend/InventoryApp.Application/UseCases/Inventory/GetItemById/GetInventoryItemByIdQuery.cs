namespace InventoryApp.Application.UseCases.Inventory.GetItemById;

public record GetInventoryItemByIdQuery(Guid ItemId, Guid UserId);
