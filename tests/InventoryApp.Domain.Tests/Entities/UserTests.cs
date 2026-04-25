using FluentAssertions;
using InventoryApp.Domain.Entities;

namespace InventoryApp.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var result = User.Create("Alice", "alice@example.com", "hashedpw");
        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Alice");
        result.Value.Email.Should().Be("alice@example.com");
        result.Value.Id.Should().NotBeEmpty();
        result.Value.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithEmptyName_ShouldFail()
    {
        var result = User.Create("", "alice@example.com", "hashedpw");
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Create_WithWhitespaceName_ShouldFail()
    {
        var result = User.Create("   ", "alice@example.com", "hashedpw");
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Create_WithNameExceeding100Chars_ShouldFail()
    {
        var result = User.Create(new string('A', 101), "alice@example.com", "hashedpw");
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Create_WithInvalidEmail_ShouldFail()
    {
        var result = User.Create("Alice", "not-an-email", "hashedpw");
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Create_WithEmptyEmail_ShouldFail()
    {
        var result = User.Create("Alice", "", "hashedpw");
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Create_ShouldNormalizeEmailToLowercase()
    {
        var result = User.Create("Alice", "ALICE@EXAMPLE.COM", "hashedpw");
        result.IsSuccess.Should().BeTrue();
        result.Value!.Email.Should().Be("alice@example.com");
    }
}
