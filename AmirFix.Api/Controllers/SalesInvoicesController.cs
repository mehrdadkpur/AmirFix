using AmirFix.Application.Features.SalesInvoices.AddItem;
using AmirFix.Application.Features.SalesInvoices.Cancel;
using AmirFix.Application.Features.SalesInvoices.Confirm;
using AmirFix.Application.Features.SalesInvoices.Create;
using AmirFix.Application.Features.SalesInvoices.GetAll;
using AmirFix.Application.Features.SalesInvoices.GetById;
using AmirFix.Application.Features.SalesInvoices.GetItems;
using AmirFix.Application.Features.SalesInvoices.GetPerformanceReport;
using AmirFix.Application.Features.SalesInvoices.RemoveItem;
using AmirFix.Application.Features.SalesInvoices.UpdateItem;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/sales-invoices")]
public sealed class SalesInvoicesController : ControllerBase
{
    private readonly ISender _sender;

    public SalesInvoicesController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await _sender.Send(new GetAllSalesInvoicesQuery(), cancellationToken));

    [HttpGet("report/performance")]
    public async Task<IActionResult> GetPerformanceReport(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        CancellationToken cancellationToken)
        => Ok(await _sender.Send(
            new GetSalesPerformanceReportQuery(fromDate, toDate), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSalesInvoiceByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateSalesInvoiceCommand command,
        CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet("{id:guid}/items")]
    public async Task<IActionResult> GetItems(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await _sender.Send(new GetSalesInvoiceByIdQuery(id), cancellationToken);
        if (invoice is null) return NotFound();
        return Ok(await _sender.Send(new GetSalesInvoiceItemsQuery(id), cancellationToken));
    }

    [HttpPost("{id:guid}/items")]
    public async Task<IActionResult> AddItem(
        Guid id,
        [FromBody] AddSalesInvoiceItemCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.SalesInvoiceId)
            return BadRequest("Sales invoice ID in route and body must match.");
        var itemId = await _sender.Send(command, cancellationToken);
        return Ok(new { id = itemId });
    }

    [HttpPut("items/{itemId:guid}")]
    public async Task<IActionResult> UpdateItem(
        Guid itemId,
        [FromBody] UpdateSalesInvoiceItemCommand command,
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
        await _sender.Send(new RemoveSalesInvoiceItemCommand(itemId), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new ConfirmSalesInvoiceCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new CancelSalesInvoiceCommand(id), cancellationToken);
        return NoContent();
    }
}