using InventoryApp.Application.Services;
using InventoryApp.Domain.Repositories;
using InventoryApp.Domain.Services;
using InventoryApp.Infrastructure.Auth;
using InventoryApp.Infrastructure.Persistence;
using InventoryApp.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Sqlite") ?? "Data Source=inventory.db";

        var factory = new SqliteConnectionFactory(connectionString);
        DatabaseInitializer.Initialize(factory);
        DatabaseInitializer.Seed(factory);

        services.AddSingleton<ISqliteConnectionFactory>(_ => factory);
        services.AddScoped<IUserRepository, SqliteUserRepository>();
        services.AddScoped<IInventoryItemRepository, SqliteInventoryItemRepository>();

        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
        services.AddScoped<IJwtService, JwtService>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

        return services;
    }
}
