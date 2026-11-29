using AmirFix.Application.Features.PurchaseInvoices.AddItem;
using AmirFix.Application.Features.PurchaseInvoices.Cancel;
using AmirFix.Application.Features.PurchaseInvoices.Confirm;
using AmirFix.Application.Features.PurchaseInvoices.Create;
using AmirFix.Application.Features.PurchaseInvoices.GetAll;
using AmirFix.Application.Features.PurchaseInvoices.GetById;
using AmirFix.Application.Features.PurchaseInvoices.GetItems;
using AmirFix.Application.Features.PurchaseInvoices.RemoveItem;
using AmirFix.Application.Features.PurchaseInvoices.UpdateItem;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/purchase-invoices")]
public sealed class PurchaseInvoicesController : ControllerBase
{
    private readonly ISender _sender;

    public PurchaseInvoicesController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllPurchaseInvoicesQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPurchaseInvoiceByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePurchaseInvoiceCommand command,
        CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet("{id:guid}/items")]
    public async Task<IActionResult> GetItems(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await _sender.Send(new GetPurchaseInvoiceByIdQuery(id), cancellationToken);
        if (invoice is null)
            return NotFound();

        var items = await _sender.Send(new GetPurchaseInvoiceItemsQuery(id), cancellationToken);
        return Ok(items);
    }

    [HttpPost("{id:guid}/items")]
    public async Task<IActionResult> AddItem(
        Guid id,
        [FromBody] AddPurchaseInvoiceItemCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.PurchaseInvoiceId)
            return BadRequest("Purchase invoice ID in route and body must match.");

        var itemId = await _sender.Send(command, cancellationToken);
        return Ok(new { id = itemId });
    }

    [HttpPut("items/{itemId:guid}")]
    public async Task<IActionResult> UpdateItem(
        Guid itemId,
        [FromBody] UpdatePurchaseInvoiceItemCommand command,
        CancellationToken cancellationToken)
    {
        if (itemId != command.Id)
            return BadRequest("Item ID in route and body must match.");

        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("items/{itemId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid itemId, CancellationToken cancellationToken)
    {
        await _sender.Send(new RemovePurchaseInvoiceItemCommand(itemId), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new ConfirmPurchaseInvoiceCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new CancelPurchaseInvoiceCommand(id), cancellationToken);
        return NoContent();
    }
}
