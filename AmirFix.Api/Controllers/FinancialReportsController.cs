using AmirFix.Application.Features.FinancialTransactions.GetCashFlow;
using AmirFix.Application.Features.FinancialTransactions.GetDueReport;
using AmirFix.Application.Features.FinancialTransactions.GetProfitLoss;
using AmirFix.Application.Features.FinanceAccounts.GetAll;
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
    [HttpGet("due")]
    public async Task<IActionResult> GetDue([FromQuery] DateTime? asOfDate, CancellationToken cancellationToken)
        => Ok(await _sender.Send(new GetDueReportQuery(asOfDate), cancellationToken));

    [HttpGet("profit-loss")]
    public async Task<IActionResult> GetProfitLoss(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        CancellationToken cancellationToken)
        => Ok(await _sender.Send(new GetProfitLossQuery(fromDate, toDate), cancellationToken));

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] DateTime? asOfDate,
        CancellationToken cancellationToken)
    {
        var cashFlowTask = _sender.Send(new GetCashFlowQuery(fromDate, toDate), cancellationToken);
        var profitLossTask = _sender.Send(new GetProfitLossQuery(fromDate, toDate), cancellationToken);
        var dueTask = _sender.Send(new GetDueReportQuery(asOfDate), cancellationToken);
        var accountsTask = _sender.Send(new GetAllFinanceAccountsQuery(), cancellationToken);
        await Task.WhenAll(cashFlowTask, profitLossTask, dueTask, accountsTask);
        return Ok(new
        {
            CashFlow = await cashFlowTask,
            ProfitLoss = await profitLossTask,
            Due = await dueTask,
            FinanceAccounts = await accountsTask
        });
    }
}

