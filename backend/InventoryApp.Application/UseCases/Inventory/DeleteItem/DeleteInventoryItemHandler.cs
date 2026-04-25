using InventoryApp.Domain.Common;
using InventoryApp.Domain.Repositories;

namespace InventoryApp.Application.UseCases.Inventory.DeleteItem;

public class DeleteInventoryItemHandler(IInventoryItemRepository repository)
{
    public async Task<Result> Handle(DeleteInventoryItemCommand command, CancellationToken ct = default)
    {
        var item = await repository.GetByIdAsync(command.ItemId, command.UserId, ct);
        if (item is null)
            return Result.Failure("Item not found.");

        await repository.DeleteAsync(command.ItemId, command.UserId, ct);
        return Result.Success();
    }
}
