using InventoryApp.Application.DTOs;
using InventoryApp.Application.Services;
using InventoryApp.Domain.Common;
using InventoryApp.Domain.Repositories;
using InventoryApp.Domain.Services;

namespace InventoryApp.Application.UseCases.Auth.LoginUser;

public class LoginUserHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtService jwtService)
{
    public async Task<Result<AuthResponse>> Handle(LoginUserCommand command, CancellationToken ct = default)
    {
        var user = await userRepository.GetByEmailAsync(command.Email, ct);
        if (user is null)
            return Result<AuthResponse>.Failure("Invalid credentials.");

        if (!passwordHasher.Verify(command.Password, user.PasswordHash))
            return Result<AuthResponse>.Failure("Invalid credentials.");

        var token = jwtService.GenerateToken(user.Id, user.Email, user.Name);
        return Result<AuthResponse>.Success(new AuthResponse(token, user.Name, user.Email, user.Id));
    }
}
