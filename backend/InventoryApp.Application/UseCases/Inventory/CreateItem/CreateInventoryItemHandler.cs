using InventoryApp.Application.DTOs;
using InventoryApp.Domain.Common;
using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;

namespace InventoryApp.Application.UseCases.Inventory.CreateItem;

public class CreateInventoryItemHandler(IInventoryItemRepository repository)
{
    public async Task<Result<InventoryItemDto>> Handle(CreateInventoryItemCommand command, CancellationToken ct = default)
    {
        var itemResult = InventoryItem.Create(
            command.UserId, command.Name, command.Description,
            command.Quantity, command.Price);

        if (itemResult.IsFailure)
            return Result<InventoryItemDto>.Failure(itemResult.Error!);

        await repository.AddAsync(itemResult.Value!, ct);
        return Result<InventoryItemDto>.Success(MapToDto(itemResult.Value!));
    }

    private static InventoryItemDto MapToDto(InventoryItem item) =>
        new(item.Id, item.Name, item.Description, item.Quantity, item.Price, item.CreatedAt, item.UpdatedAt);
}
