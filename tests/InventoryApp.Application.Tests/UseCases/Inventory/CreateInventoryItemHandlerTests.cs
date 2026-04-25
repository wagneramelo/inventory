using FluentAssertions;
using InventoryApp.Application.UseCases.Inventory.CreateItem;
using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;
using Moq;

namespace InventoryApp.Application.Tests.UseCases.Inventory;

public class CreateInventoryItemHandlerTests
{
    private readonly Mock<IInventoryItemRepository> _repo = new();
    private readonly Guid _userId = Guid.NewGuid();

    private CreateInventoryItemHandler CreateHandler() => new(_repo.Object);

    [Fact]
    public async Task Handle_ValidCommand_AddsItemAndReturnsDto()
    {
        var result = await CreateHandler().Handle(
            new CreateInventoryItemCommand(_userId, "Widget", "desc", 10, 9.99m));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Widget");
        _repo.Verify(r => r.AddAsync(It.IsAny<InventoryItem>(), default), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidDomainData_ReturnsFailure()
    {
        var result = await CreateHandler().Handle(
            new CreateInventoryItemCommand(_userId, "", "", -1, 9.99m));

        result.IsSuccess.Should().BeFalse();
        _repo.Verify(r => r.AddAsync(It.IsAny<InventoryItem>(), default), Times.Never);
    }
}
