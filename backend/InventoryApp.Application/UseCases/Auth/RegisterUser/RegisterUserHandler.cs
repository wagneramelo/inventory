using InventoryApp.Application.DTOs;
using InventoryApp.Application.Services;
using InventoryApp.Domain.Common;
using InventoryApp.Domain.Entities;
using InventoryApp.Domain.Repositories;
using InventoryApp.Domain.Services;

namespace InventoryApp.Application.UseCases.Auth.RegisterUser;

public class RegisterUserHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtService jwtService)
{
    public async Task<Result<AuthResponse>> Handle(RegisterUserCommand command, CancellationToken ct = default)
    {
        if (await userRepository.EmailExistsAsync(command.Email, ct))
            return Result<AuthResponse>.Failure("Email already registered.");

        var passwordHash = passwordHasher.Hash(command.Password);
        var userResult = User.Create(command.Name, command.Email, passwordHash);
        if (userResult.IsFailure)
            return Result<AuthResponse>.Failure(userResult.Error!);

        await userRepository.AddAsync(userResult.Value!, ct);

        var token = jwtService.GenerateToken(userResult.Value!.Id, userResult.Value.Email, userResult.Value.Name);
        return Result<AuthResponse>.Success(new AuthResponse(token, userResult.Value.Name, userResult.Value.Email, userResult.Value.Id));
    }
}
