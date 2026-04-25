using FluentAssertions;
using InventoryApp.Domain.Entities;

namespace InventoryApp.Domain.Tests.Entities;

public class InventoryItemTests
{
    private readonly Guid _userId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var result = InventoryItem.Create(_userId, "Widget", "A widget", 10, 9.99m);
        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Widget");
        result.Value.Quantity.Should().Be(10);
        result.Value.Price.Should().Be(9.99m);
        result.Value.UserId.Should().Be(_userId);
    }

    [Fact]
    public void Create_WithNegativeQuantity_ShouldFail()
    {
        var result = InventoryItem.Create(_userId, "Widget", "", -1, 9.99m);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Quantity");
    }

    [Fact]
    public void Create_WithNegativePrice_ShouldFail()
    {
        var result = InventoryItem.Create(_userId, "Widget", "", 1, -0.01m);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Price");
    }

    [Fact]
    public void Create_WithEmptyName_ShouldFail()
    {
        var result = InventoryItem.Create(_userId, "", "", 1, 9.99m);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Update_WithValidData_ShouldChangeFields()
    {
        var item = InventoryItem.Create(_userId, "Widget", "", 10, 9.99m).Value!;
        var originalUpdatedAt = item.UpdatedAt;

        var result = item.Update("Updated Widget", "desc", 20, 19.99m);

        result.IsSuccess.Should().BeTrue();
        item.Name.Should().Be("Updated Widget");
        item.Quantity.Should().Be(20);
        item.Price.Should().Be(19.99m);
        item.UpdatedAt.Should().BeOnOrAfter(originalUpdatedAt);
    }

    [Fact]
    public void Update_WithNegativeQuantity_ShouldFail()
    {
        var item = InventoryItem.Create(_userId, "Widget", "", 10, 9.99m).Value!;
        var result = item.Update("Widget", "", -1, 9.99m);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Update_ShouldNotChangeFieldsOnFailure()
    {
        var item = InventoryItem.Create(_userId, "Widget", "", 10, 9.99m).Value!;
        item.Update("Widget", "", -1, 9.99m);
        item.Quantity.Should().Be(10);
    }
}
