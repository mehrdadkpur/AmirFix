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
        [FromBody] CreateAndApplyStockAdjustmentCommand command,
        CancellationToken cancellationToken)
    {
        var adjustmentId = await _sender.Send(command, cancellationToken);
        return Ok(new { id = adjustmentId });
    }
}