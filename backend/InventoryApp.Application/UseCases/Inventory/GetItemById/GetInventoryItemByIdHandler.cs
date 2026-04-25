using InventoryApp.Application.DTOs;
using InventoryApp.Domain.Common;
using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;

namespace InventoryApp.Application.UseCases.Inventory.GetItemById;

public class GetInventoryItemByIdHandler(IInventoryItemRepository repository)
{
    public async Task<Result<InventoryItemDto>> Handle(GetInventoryItemByIdQuery query, CancellationToken ct = default)
    {
        var item = await repository.GetByIdAsync(query.ItemId, query.UserId, ct);
        if (item is null)
            return Result<InventoryItemDto>.Failure("Item not found.");

        return Result<InventoryItemDto>.Success(MapToDto(item));
    }

    private static InventoryItemDto MapToDto(InventoryItem item) =>
        new(item.Id, item.Name, item.Description, item.Quantity, item.Price, item.CreatedAt, item.UpdatedAt);
}
