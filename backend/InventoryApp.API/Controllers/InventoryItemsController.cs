using System.Security.Claims;
using InventoryApp.API.Models;
using InventoryApp.Application.UseCases.Inventory.CreateItem;
using InventoryApp.Application.UseCases.Inventory.DeleteItem;
using InventoryApp.Application.UseCases.Inventory.GetItemById;
using InventoryApp.Application.UseCases.Inventory.GetItems;
using InventoryApp.Application.UseCases.Inventory.UpdateItem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApp.API.Controllers;

[ApiController]
[Route("api/inventory")]
[Authorize]
public class InventoryItemsController(
    CreateInventoryItemHandler createHandler,
    GetInventoryItemsHandler getItemsHandler,
    GetInventoryItemByIdHandler getByIdHandler,
    UpdateInventoryItemHandler updateHandler,
    DeleteInventoryItemHandler deleteHandler) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await getItemsHandler.Handle(new GetInventoryItemsQuery(CurrentUserId), ct);
        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await getByIdHandler.Handle(new GetInventoryItemByIdQuery(id, CurrentUserId), ct);

        if (result.IsFailure)
            return NotFound(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInventoryItemRequest request, CancellationToken ct)
    {
        var result = await createHandler.Handle(
            new CreateInventoryItemCommand(CurrentUserId, request.Name, request.Description, request.Quantity, request.Price), ct);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateInventoryItemRequest request, CancellationToken ct)
    {
        var result = await updateHandler.Handle(
            new UpdateInventoryItemCommand(id, CurrentUserId, request.Name, request.Description, request.Quantity, request.Price), ct);

        if (result.IsFailure)
            return result.Error!.Contains("not found") ? NotFound(new { error = result.Error }) : BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await deleteHandler.Handle(new DeleteInventoryItemCommand(id, CurrentUserId), ct);

        if (result.IsFailure)
            return NotFound(new { error = result.Error });

        return NoContent();
    }
}
