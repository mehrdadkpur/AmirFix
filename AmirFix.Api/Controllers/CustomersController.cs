using AmirFix.Application.Features.Customers.Create;
using AmirFix.Application.Features.Customers.GetAll;
using AmirFix.Application.Features.Customers.GetById;
using AmirFix.Application.Features.Customers.Update;
using AmirFix.Application.Features.Customers.Activate;
using AmirFix.Application.Features.Customers.Deactivate;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController : ControllerBase
{
    private readonly ISender _sender;
    public CustomersController(ISender sender) => _sender = sender;
    [HttpGet] public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await _sender.Send(new GetAllCustomersQuery(), ct));
    [HttpGet("{id:guid}")] public async Task<IActionResult> GetById(Guid id, CancellationToken ct) { var x = await _sender.Send(new GetCustomerByIdQuery(id), ct); return x is null ? NotFound() : Ok(x); }
    [HttpPost] public async Task<IActionResult> Create(CreateCustomerCommand command, CancellationToken ct) { var id = await _sender.Send(command, ct); return CreatedAtAction(nameof(GetById), new { id }, new { id }); }
    [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id, UpdateCustomerCommand command, CancellationToken ct) { if (id != command.Id) return BadRequest(); await _sender.Send(command, ct); return NoContent(); }
    [HttpPost("{id:guid}/activate")] public async Task<IActionResult> Activate(Guid id, CancellationToken ct) { await _sender.Send(new ActivateCustomerCommand(id), ct); return NoContent(); }
    [HttpPost("{id:guid}/deactivate")] public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct) { await _sender.Send(new DeactivateCustomerCommand(id), ct); return NoContent(); }
}