using AmirFix.Application.Features.InventoryTransactions.GetAll;
using AmirFix.Application.Features.InventoryTransactions.GetById;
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
        var transactions = await _sender.Send(
            new GetAllInventoryTransactionsQuery(),
            cancellationToken);

        return Ok(transactions);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var transaction = await _sender.Send(
            new GetInventoryTransactionByIdQuery(id),
            cancellationToken);

        return transaction is null ? NotFound() : Ok(transaction);
    }
}