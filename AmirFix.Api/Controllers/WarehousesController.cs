using AmirFix.Application.Features.Warehouses.Activate;
using AmirFix.Application.Features.Warehouses.Create;
using AmirFix.Application.Features.Warehouses.Deactivate;
using AmirFix.Application.Features.Warehouses.GetAll;
using AmirFix.Application.Features.Warehouses.GetById;
using AmirFix.Application.Features.Warehouses.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WarehousesController : ControllerBase
{
    private readonly ISender _sender;
    public WarehousesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllWarehousesQuery(), cancellationToken);
        return Ok(result);
    }
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetWarehouseByIdQuery(id), cancellationToken);
        return Ok(result);
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateWarehouseCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateWarehouseCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest();

        await _sender.Send(command, cancellationToken);

        return NoContent();
    }
    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new ActivateWarehouseCommand(id), cancellationToken);

        return NoContent();
    }
    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateWarehouseCommand(id), cancellationToken);

        return NoContent();
    }
}