using InventoryApp.API.Models;
using InventoryApp.Application.UseCases.Auth.LoginUser;
using InventoryApp.Application.UseCases.Auth.RegisterUser;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApp.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(RegisterUserHandler registerHandler, LoginUserHandler loginHandler) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var result = await registerHandler.Handle(new RegisterUserCommand(request.Name, request.Email, request.Password), ct);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(Register), result.Value);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await loginHandler.Handle(new LoginUserCommand(request.Email, request.Password), ct);

        if (result.IsFailure)
            return Unauthorized(new { error = result.Error });

        return Ok(result.Value);
    }
}
