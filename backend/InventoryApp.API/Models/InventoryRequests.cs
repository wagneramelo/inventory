using System.ComponentModel.DataAnnotations;

namespace InventoryApp.API.Models;

public record CreateInventoryItemRequest(
    [Required, MaxLength(200)] string Name,
    string Description,
    [Range(0, int.MaxValue)] int Quantity,
    [Range(0, double.MaxValue)] decimal Price);

public record UpdateInventoryItemRequest(
    [Required, MaxLength(200)] string Name,
    string Description,
    [Range(0, int.MaxValue)] int Quantity,
    [Range(0, double.MaxValue)] decimal Price);
