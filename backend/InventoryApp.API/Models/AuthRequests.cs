using System.ComponentModel.DataAnnotations;

namespace InventoryApp.API.Models;

public record RegisterRequest(
    [Required, MaxLength(100)] string Name,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);
