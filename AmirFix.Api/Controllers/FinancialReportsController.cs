using AmirFix.Application.Features.FinancialTransactions.GetCashFlow;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/financial-reports")]
public sealed class FinancialReportsController : ControllerBase
{
    private readonly ISender _sender;

    public FinancialReportsController(ISender sender) => _sender = sender;

    [HttpGet("cash-flow")]
    public async Task<IActionResult> GetCashFlow(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        CancellationToken cancellationToken)
    {
        var report = await _sender.Send(
            new GetCashFlowQuery(fromDate, toDate), cancellationToken);
        return Ok(report);
    }
}
