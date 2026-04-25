namespace InventoryApp.Application.UseCases.Auth.RegisterUser;

public record RegisterUserCommand(string Name, string Email, string Password);
