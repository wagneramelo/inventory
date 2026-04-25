using InventoryApp.Application.DTOs;
using InventoryApp.Domain.Common;
using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;

namespace InventoryApp.Application.UseCases.Inventory.UpdateItem;

public class UpdateInventoryItemHandler(IInventoryItemRepository repository)
{
    public async Task<Result<InventoryItemDto>> Handle(UpdateInventoryItemCommand command, CancellationToken ct = default)
    {
        var item = await repository.GetByIdAsync(command.ItemId, command.UserId, ct);
        if (item is null)
            return Result<InventoryItemDto>.Failure("Item not found.");

        var updateResult = item.Update(command.Name, command.Description, command.Quantity, command.Price);
        if (updateResult.IsFailure)
            return Result<InventoryItemDto>.Failure(updateResult.Error!);

        await repository.UpdateAsync(item, ct);
        return Result<InventoryItemDto>.Success(MapToDto(item));
    }

    private static InventoryItemDto MapToDto(InventoryItem item) =>
        new(item.Id, item.Name, item.Description, item.Quantity, item.Price, item.CreatedAt, item.UpdatedAt);
}
