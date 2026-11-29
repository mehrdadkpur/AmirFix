using AmirFix.Application.Features.PaymentMethods.Create;
using AmirFix.Application.Features.PaymentMethods.GetAll;
using AmirFix.Application.Features.PaymentMethods.GetById;
using AmirFix.Application.Features.PaymentMethods.Update;
using AmirFix.Application.Features.PaymentMethods.Activate;
using AmirFix.Application.Features.PaymentMethods.Deactivate;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PaymentMethodsController : ControllerBase
{
    private readonly ISender _sender;
    public PaymentMethodsController(ISender sender) => _sender = sender;
    [HttpGet] public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await _sender.Send(new GetAllPaymentMethodsQuery(), ct));
    [HttpGet("{id:guid}")] public async Task<IActionResult> GetById(Guid id, CancellationToken ct) { var x = await _sender.Send(new GetPaymentMethodByIdQuery(id), ct); return x is null ? NotFound() : Ok(x); }
    [HttpPost] public async Task<IActionResult> Create(CreatePaymentMethodCommand command, CancellationToken ct) { var id = await _sender.Send(command, ct); return CreatedAtAction(nameof(GetById), new { id }, new { id }); }
    [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id, UpdatePaymentMethodCommand command, CancellationToken ct) { if (id != command.Id) return BadRequest(); await _sender.Send(command, ct); return NoContent(); }
    [HttpPost("{id:guid}/activate")] public async Task<IActionResult> Activate(Guid id, CancellationToken ct) { await _sender.Send(new ActivatePaymentMethodCommand(id), ct); return NoContent(); }
    [HttpPost("{id:guid}/deactivate")] public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct) { await _sender.Send(new DeactivatePaymentMethodCommand(id), ct); return NoContent(); }
}