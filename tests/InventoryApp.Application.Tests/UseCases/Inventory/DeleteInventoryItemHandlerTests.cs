using FluentAssertions;
using InventoryApp.Application.UseCases.Inventory.DeleteItem;
using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;
using Moq;

namespace InventoryApp.Application.Tests.UseCases.Inventory;

public class DeleteInventoryItemHandlerTests
{
    private readonly Mock<IInventoryItemRepository> _repo = new();
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _itemId = Guid.NewGuid();

    private DeleteInventoryItemHandler CreateHandler() => new(_repo.Object);

    [Fact]
    public async Task Handle_ItemNotFound_ReturnsFailure()
    {
        _repo.Setup(r => r.GetByIdAsync(_itemId, _userId, default)).ReturnsAsync((InventoryItem?)null);

        var result = await CreateHandler().Handle(new DeleteInventoryItemCommand(_itemId, _userId));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("not found");
    }

    [Fact]
    public async Task Handle_ValidCommand_CallsDelete()
    {
        var item = InventoryItem.Create(_userId, "Widget", "", 10, 9.99m).Value!;
        _repo.Setup(r => r.GetByIdAsync(_itemId, _userId, default)).ReturnsAsync(item);

        var result = await CreateHandler().Handle(new DeleteInventoryItemCommand(_itemId, _userId));

        result.IsSuccess.Should().BeTrue();
        _repo.Verify(r => r.DeleteAsync(_itemId, _userId, default), Times.Once);
    }
}
