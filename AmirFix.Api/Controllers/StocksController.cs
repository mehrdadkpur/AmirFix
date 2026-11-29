using AmirFix.Application.Features.Stocks.GetAll;
using AmirFix.Application.Features.Stocks.GetById;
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
        var stocks = await _sender.Send(new GetAllStocksQuery(), cancellationToken);
        return Ok(stocks);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var stock = await _sender.Send(new GetStockByIdQuery(id), cancellationToken);
        return stock is null ? NotFound() : Ok(stock);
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