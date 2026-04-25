using FluentAssertions;
using InventoryApp.Domain.Entities;
using InventoryApp.Infrastructure.Persistence.Repositories;

namespace InventoryApp.Infrastructure.Tests.Repositories;

public class SqliteInventoryItemRepositoryTests : SqliteTestBase
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _otherUserId = Guid.NewGuid();

    private SqliteInventoryItemRepository CreateRepo() => new(ConnectionFactory);

    private async Task SeedUser(Guid userId)
    {
        var userRepo = new SqliteUserRepository(ConnectionFactory);
        var user = User.Reconstitute(userId, "User", $"{userId}@test.com", "hash", DateTime.UtcNow);
        await userRepo.AddAsync(user);
    }

    private static InventoryItem MakeItem(Guid userId) =>
        InventoryItem.Create(userId, "Widget", "desc", 10, 9.99m).Value!;

    [Fact]
    public async Task AddAsync_ThenGetAll_ReturnsItemsForUser()
    {
        await SeedUser(_userId);
        var repo = CreateRepo();
        var item = MakeItem(_userId);

        await repo.AddAsync(item);
        var items = await repo.GetAllByUserAsync(_userId);

        items.Should().HaveCount(1);
        items[0].Id.Should().Be(item.Id);
    }

    [Fact]
    public async Task GetAllByUser_DoesNotReturnOtherUsersItems()
    {
        await SeedUser(_userId);
        await SeedUser(_otherUserId);
        var repo = CreateRepo();

        await repo.AddAsync(MakeItem(_userId));
        await repo.AddAsync(MakeItem(_otherUserId));

        var items = await repo.GetAllByUserAsync(_userId);
        items.Should().HaveCount(1);
        items[0].UserId.Should().Be(_userId);
    }

    [Fact]
    public async Task GetByIdAsync_WrongUserId_ReturnsNull()
    {
        await SeedUser(_userId);
        await SeedUser(_otherUserId);
        var repo = CreateRepo();
        var item = MakeItem(_userId);

        await repo.AddAsync(item);
        var fetched = await repo.GetByIdAsync(item.Id, _otherUserId);

        fetched.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_ChangesFields()
    {
        await SeedUser(_userId);
        var repo = CreateRepo();
        var item = MakeItem(_userId);
        await repo.AddAsync(item);

        item.Update("Updated", "new desc", 99, 49.99m);
        await repo.UpdateAsync(item);

        var fetched = await repo.GetByIdAsync(item.Id, _userId);
        fetched!.Name.Should().Be("Updated");
        fetched.Quantity.Should().Be(99);
        fetched.Price.Should().BeApproximately(49.99m, 0.001m);
    }

    [Fact]
    public async Task DeleteAsync_ThenGetById_ReturnsNull()
    {
        await SeedUser(_userId);
        var repo = CreateRepo();
        var item = MakeItem(_userId);
        await repo.AddAsync(item);

        await repo.DeleteAsync(item.Id, _userId);
        var fetched = await repo.GetByIdAsync(item.Id, _userId);

        fetched.Should().BeNull();
    }
}
