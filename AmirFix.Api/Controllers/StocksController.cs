using AmirFix.Application.Features.Stocks.GetAll;
using AmirFix.Application.Features.Stocks.GetById;
using AmirFix.Application.Features.Stocks.GetReport;
using AmirFix.Application.Features.Stocks.GetSummary;
using AmirFix.Application.Features.Stocks.SetMinimumQuantity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/stocks")]
public sealed class StocksController : ControllerBase
{
    private readonly ISender _sender;

    public StocksController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllStocksQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStockSummaryQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("report")]
    public async Task<IActionResult> GetReport(
        [FromQuery] Guid? warehouseId,
        [FromQuery] Guid? productId,
        [FromQuery] bool belowMinimumOnly = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(
            new GetStockReportQuery(warehouseId, productId, belowMinimumOnly),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStockByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{id:guid}/minimum-quantity")]
    public async Task<IActionResult> SetMinimumQuantity(
        Guid id,
        [FromBody] SetMinimumQuantityRequest request,
        CancellationToken cancellationToken)
    {
        await _sender.Send(
            new SetStockMinimumQuantityCommand(id, request.MinimumQuantity),
            cancellationToken);

        return NoContent();
    }

    public sealed record SetMinimumQuantityRequest(decimal MinimumQuantity);
}
