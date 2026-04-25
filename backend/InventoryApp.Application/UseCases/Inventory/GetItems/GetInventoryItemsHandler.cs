using InventoryApp.Application.DTOs;
using InventoryApp.Domain.Common;
using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;

namespace InventoryApp.Application.UseCases.Inventory.GetItems;

public class GetInventoryItemsHandler(IInventoryItemRepository repository)
{
    public async Task<Result<IReadOnlyList<InventoryItemDto>>> Handle(GetInventoryItemsQuery query, CancellationToken ct = default)
    {
        var items = await repository.GetAllByUserAsync(query.UserId, ct);
        var dtos = items.Select(MapToDto).ToList();
        return Result<IReadOnlyList<InventoryItemDto>>.Success(dtos);
    }

    private static InventoryItemDto MapToDto(InventoryItem item) =>
        new(item.Id, item.Name, item.Description, item.Quantity, item.Price, item.CreatedAt, item.UpdatedAt);
}
