using FluentAssertions;
using InventoryApp.Domain.Entities;
using InventoryApp.Infrastructure.Persistence.Repositories;
using Microsoft.Data.Sqlite;

namespace InventoryApp.Infrastructure.Tests.Repositories;

public class SqliteUserRepositoryTests : SqliteTestBase
{
    private SqliteUserRepository CreateRepo() => new(ConnectionFactory);

    private static User MakeUser(string email = "alice@example.com") =>
        User.Create("Alice", email, "hashed").Value!;

    [Fact]
    public async Task AddAsync_ThenGetByEmail_ReturnsCorrectUser()
    {
        var user = MakeUser();
        var repo = CreateRepo();

        await repo.AddAsync(user);
        var fetched = await repo.GetByEmailAsync(user.Email);

        fetched.Should().NotBeNull();
        fetched!.Id.Should().Be(user.Id);
        fetched.Name.Should().Be(user.Name);
        fetched.Email.Should().Be(user.Email);
    }

    [Fact]
    public async Task AddAsync_ThenGetById_ReturnsCorrectUser()
    {
        var user = MakeUser();
        var repo = CreateRepo();

        await repo.AddAsync(user);
        var fetched = await repo.GetByIdAsync(user.Id);

        fetched.Should().NotBeNull();
        fetched!.Id.Should().Be(user.Id);
    }

    [Fact]
    public async Task GetByEmail_NotFound_ReturnsNull()
    {
        var fetched = await CreateRepo().GetByEmailAsync("nobody@example.com");
        fetched.Should().BeNull();
    }

    [Fact]
    public async Task EmailExistsAsync_WhenExists_ReturnsTrue()
    {
        var user = MakeUser();
        var repo = CreateRepo();

        await repo.AddAsync(user);
        var exists = await repo.EmailExistsAsync(user.Email);

        exists.Should().BeTrue();
    }

    [Fact]
    public async Task EmailExistsAsync_WhenNotExists_ReturnsFalse()
    {
        var exists = await CreateRepo().EmailExistsAsync("ghost@example.com");
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task AddAsync_DuplicateEmail_ThrowsSqliteException()
    {
        var user1 = MakeUser();
        var user2 = MakeUser();
        var repo = CreateRepo();

        await repo.AddAsync(user1);
        var act = async () => await repo.AddAsync(user2);

        await act.Should().ThrowAsync<SqliteException>();
    }
}
