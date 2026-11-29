using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.InventoryTransactions.GetById;

public sealed class GetInventoryTransactionByIdHandler
    : IRequestHandler<GetInventoryTransactionByIdQuery, InventoryTransaction?>
{
    private readonly IInventoryTransactionRepository _transactions;

    public GetInventoryTransactionByIdHandler(IInventoryTransactionRepository transactions)
    {
        _transactions = transactions;
    }

    public Task<InventoryTransaction?> Handle(
        GetInventoryTransactionByIdQuery request,
        CancellationToken cancellationToken)
    {
        return _transactions.GetByIdAsync(request.Id, cancellationToken);
    }
}