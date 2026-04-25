using FluentAssertions;
using InventoryApp.Application.Services;
using InventoryApp.Application.UseCases.Auth.LoginUser;
using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;
using InventoryApp.Domain.Services;
using Moq;

namespace InventoryApp.Application.Tests.UseCases.Auth;

public class LoginUserHandlerTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtService> _jwtService = new();

    private LoginUserHandler CreateHandler() =>
        new(_userRepo.Object, _passwordHasher.Object, _jwtService.Object);

    private static User MakeUser() =>
        User.Create("Alice", "alice@example.com", "hashed").Value!;

    [Fact]
    public async Task Handle_UserNotFound_ReturnsFailure()
    {
        _userRepo.Setup(r => r.GetByEmailAsync("alice@example.com", default)).ReturnsAsync((User?)null);

        var result = await CreateHandler().Handle(new LoginUserCommand("alice@example.com", "pass"));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid credentials.");
    }

    [Fact]
    public async Task Handle_WrongPassword_ReturnsFailure()
    {
        var user = MakeUser();
        _userRepo.Setup(r => r.GetByEmailAsync("alice@example.com", default)).ReturnsAsync(user);
        _passwordHasher.Setup(p => p.Verify("wrongpass", user.PasswordHash)).Returns(false);

        var result = await CreateHandler().Handle(new LoginUserCommand("alice@example.com", "wrongpass"));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid credentials.");
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsToken()
    {
        var user = MakeUser();
        _userRepo.Setup(r => r.GetByEmailAsync("alice@example.com", default)).ReturnsAsync(user);
        _passwordHasher.Setup(p => p.Verify("pass", user.PasswordHash)).Returns(true);
        _jwtService.Setup(j => j.GenerateToken(user.Id, user.Email, user.Name)).Returns("jwt-token");

        var result = await CreateHandler().Handle(new LoginUserCommand("alice@example.com", "pass"));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Token.Should().Be("jwt-token");
    }
}
