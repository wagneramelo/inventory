namespace InventoryApp.Application.Services;

public interface IJwtService
{
    string GenerateToken(Guid userId, string email, string name);
}
