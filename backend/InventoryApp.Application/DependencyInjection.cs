using InventoryApp.Application.UseCases.Auth.LoginUser;
using InventoryApp.Application.UseCases.Auth.RegisterUser;
using InventoryApp.Application.UseCases.Inventory.CreateItem;
using InventoryApp.Application.UseCases.Inventory.DeleteItem;
using InventoryApp.Application.UseCases.Inventory.GetItemById;
using InventoryApp.Application.UseCases.Inventory.GetItems;
using InventoryApp.Application.UseCases.Inventory.UpdateItem;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<RegisterUserHandler>();
        services.AddScoped<LoginUserHandler>();
        services.AddScoped<CreateInventoryItemHandler>();
        services.AddScoped<GetInventoryItemsHandler>();
        services.AddScoped<GetInventoryItemByIdHandler>();
        services.AddScoped<UpdateInventoryItemHandler>();
        services.AddScoped<DeleteInventoryItemHandler>();
        return services;
    }
}
