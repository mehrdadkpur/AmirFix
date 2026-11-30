using AmirFix.Application.Features.FinanceAccounts.Create;
using AmirFix.Application.Features.FinanceAccounts.GetAll;
using AmirFix.Application.Features.FinanceAccounts.GetLedger;
using AmirFix.Application.Features.FinanceAccounts.Transfer;
using AmirFix.Application.Features.FinanceAccounts.Update;
using AmirFix.Application.Features.FinanceAccounts.SetActive;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/finance-accounts")]
public sealed class FinanceAccountsController : ControllerBase
{
    public sealed record UpdateFinanceAccountBody(string Name, AmirFix.Domain.Entities.Finance.FinanceAccountType Type, string? BankName, string? AccountNumber, string? Iban);
    public sealed record SetFinanceAccountActiveBody(bool IsActive);

    private readonly ISender _sender;
    public FinanceAccountsController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await _sender.Send(new GetAllFinanceAccountsQuery(), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFinanceAccountCommand command, CancellationToken ct)
        => Ok(await _sender.Send(command, ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFinanceAccountBody body, CancellationToken ct)
        => Ok(await _sender.Send(new UpdateFinanceAccountCommand(id, body.Name, body.Type, body.BankName, body.AccountNumber, body.Iban), ct));

    [HttpPatch("{id:guid}/active")]
    public async Task<IActionResult> SetActive(Guid id, [FromBody] SetFinanceAccountActiveBody body, CancellationToken ct)
        => Ok(await _sender.Send(new SetFinanceAccountActiveCommand(id, body.IsActive), ct));

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferFinanceAccountCommand command, CancellationToken ct)
        => Ok(new { id = await _sender.Send(command, ct) });

    [HttpGet("{id:guid}/ledger")]
    public async Task<IActionResult> Ledger(Guid id, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, CancellationToken ct)
        => Ok(await _sender.Send(new GetFinanceAccountLedgerQuery(id, fromDate, toDate), ct));
}
