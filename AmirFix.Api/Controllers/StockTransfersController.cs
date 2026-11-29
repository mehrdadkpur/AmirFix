using AmirFix.Application.Features.StockTransfers.Create;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/stock-transfers")]
public sealed class StockTransfersController : ControllerBase
{
    private readonly ISender _sender;

    public StockTransfersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateStockTransferRequest request,
        CancellationToken cancellationToken)
    {
        var transferId = await _sender.Send(
            new CreateStockTransferCommand(
                request.SourceWarehouseId,
                request.DestinationWarehouseId,
                request.ProductId,
                request.Quantity,
                request.Description),
            cancellationToken);

        return Ok(new { transferId });
    }

    public sealed record CreateStockTransferRequest(
        Guid SourceWarehouseId,
        Guid DestinationWarehouseId,
        Guid ProductId,
        decimal Quantity,
        string? Description = null);
}