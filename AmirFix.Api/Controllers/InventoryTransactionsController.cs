using AmirFix.Application.Features.InventoryTransactions.GetAll;
using AmirFix.Application.Features.InventoryTransactions.GetById;
using AmirFix.Application.Features.InventoryTransactions.GetReport;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/inventory-transactions")]
public sealed class InventoryTransactionsController : ControllerBase
{
    private readonly ISender _sender;

    public InventoryTransactionsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetAllInventoryTransactionsQuery(),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("report")]
    public async Task<IActionResult> GetReport(
        [FromQuery] Guid? warehouseId,
        [FromQuery] Guid? productId,
        [FromQuery] InventoryTransactionType? type,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetInventoryTransactionReportQuery(
                warehouseId,
                productId,
                type,
                from,
                to),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetInventoryTransactionByIdQuery(id),
            cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }
}
