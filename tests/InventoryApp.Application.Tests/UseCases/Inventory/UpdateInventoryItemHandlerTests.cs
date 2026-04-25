using FluentAssertions;
using InventoryApp.Application.UseCases.Inventory.UpdateItem;
using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;
using Moq;

namespace InventoryApp.Application.Tests.UseCases.Inventory;

public class UpdateInventoryItemHandlerTests
{
    private readonly Mock<IInventoryItemRepository> _repo = new();
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _itemId = Guid.NewGuid();

    private UpdateInventoryItemHandler CreateHandler() => new(_repo.Object);

    private InventoryItem MakeItem() =>
        InventoryItem.Create(_userId, "Widget", "", 10, 9.99m).Value!;

    [Fact]
    public async Task Handle_ItemNotFound_ReturnsFailure()
    {
        _repo.Setup(r => r.GetByIdAsync(_itemId, _userId, default)).ReturnsAsync((InventoryItem?)null);

        var result = await CreateHandler().Handle(
            new UpdateInventoryItemCommand(_itemId, _userId, "New Name", "", 5, 5m));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("not found");
    }

    [Fact]
    public async Task Handle_ValidCommand_UpdatesAndReturnsDto()
    {
        var item = MakeItem();
        _repo.Setup(r => r.GetByIdAsync(_itemId, _userId, default)).ReturnsAsync(item);

        var result = await CreateHandler().Handle(
            new UpdateInventoryItemCommand(_itemId, _userId, "Updated", "desc", 20, 19.99m));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Updated");
        _repo.Verify(r => r.UpdateAsync(item, default), Times.Once);
    }
}
