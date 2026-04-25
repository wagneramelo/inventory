using FluentAssertions;
using InventoryApp.Application.Services;
using InventoryApp.Application.UseCases.Auth.RegisterUser;
using InventoryApp.Domain.Repositories;
using InventoryApp.Domain.Services;
using Moq;

namespace InventoryApp.Application.Tests.UseCases.Auth;

public class RegisterUserHandlerTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtService> _jwtService = new();

    private RegisterUserHandler CreateHandler() =>
        new(_userRepo.Object, _passwordHasher.Object, _jwtService.Object);

    [Fact]
    public async Task Handle_EmailAlreadyExists_ReturnsFailure()
    {
        _userRepo.Setup(r => r.EmailExistsAsync("alice@example.com", default)).ReturnsAsync(true);

        var result = await CreateHandler().Handle(new RegisterUserCommand("Alice", "alice@example.com", "pass"));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("already registered");
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesUserAndReturnsToken()
    {
        _userRepo.Setup(r => r.EmailExistsAsync("alice@example.com", default)).ReturnsAsync(false);
        _passwordHasher.Setup(p => p.Hash("pass")).Returns("hashed");
        _jwtService.Setup(j => j.GenerateToken(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>()))
                   .Returns("jwt-token");

        var result = await CreateHandler().Handle(new RegisterUserCommand("Alice", "alice@example.com", "pass"));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Token.Should().Be("jwt-token");
        result.Value.Name.Should().Be("Alice");
        _userRepo.Verify(r => r.AddAsync(It.IsAny<Domain.Entities.User>(), default), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidUserData_ReturnsFailure()
    {
        _userRepo.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
        _passwordHasher.Setup(p => p.Hash(It.IsAny<string>())).Returns("hashed");

        var result = await CreateHandler().Handle(new RegisterUserCommand("", "alice@example.com", "pass"));

        result.IsSuccess.Should().BeFalse();
        _userRepo.Verify(r => r.AddAsync(It.IsAny<Domain.Entities.User>(), default), Times.Never);
    }
}
