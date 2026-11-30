using AmirFix.Application.Features.FinanceAccounts.Create;
using AmirFix.Application.Features.FinanceAccounts.GetAll;
using AmirFix.Application.Features.FinanceAccounts.GetLedger;
using AmirFix.Application.Features.FinanceAccounts.Transfer;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/finance-accounts")]
public sealed class FinanceAccountsController : ControllerBase
{
    private readonly ISender _sender;
    public FinanceAccountsController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await _sender.Send(new GetAllFinanceAccountsQuery(), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFinanceAccountCommand command, CancellationToken ct)
        => Ok(await _sender.Send(command, ct));

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferFinanceAccountCommand command, CancellationToken ct)
        => Ok(new { id = await _sender.Send(command, ct) });

    [HttpGet("{id:guid}/ledger")]
    public async Task<IActionResult> Ledger(Guid id, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, CancellationToken ct)
        => Ok(await _sender.Send(new GetFinanceAccountLedgerQuery(id, fromDate, toDate), ct));
}
