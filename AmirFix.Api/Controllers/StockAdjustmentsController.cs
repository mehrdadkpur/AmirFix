using AmirFix.Application.Features.StockAdjustments.CreateAndApply;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/stock-adjustments")]
public sealed class StockAdjustmentsController : ControllerBase
{
    private readonly ISender _sender;

    public StockAdjustmentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateStockAdjustmentRequest request,
        CancellationToken cancellationToken)
    {
        var id = await _sender.Send(
            new CreateAndApplyStockAdjustmentCommand(
                request.WarehouseId,
                request.ProductId,
                request.Quantity,
                request.IsIncrease,
                request.Reason),
            cancellationToken);

        return Ok(new { id });
    }

    public sealed record CreateStockAdjustmentRequest(
        Guid WarehouseId,
        Guid ProductId,
        decimal Quantity,
        bool IsIncrease,
        string? Reason);
}