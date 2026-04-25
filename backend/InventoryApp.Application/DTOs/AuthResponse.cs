namespace InventoryApp.Application.DTOs;

public record AuthResponse(string Token, string Name, string Email, Guid UserId);
