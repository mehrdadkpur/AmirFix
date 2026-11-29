using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.InventoryTransactions.GetAll;

public sealed class GetAllInventoryTransactionsHandler
    : IRequestHandler<GetAllInventoryTransactionsQuery, IReadOnlyList<InventoryTransaction>>
{
    private readonly IInventoryTransactionRepository _transactions;

    public GetAllInventoryTransactionsHandler(IInventoryTransactionRepository transactions)
    {
        _transactions = transactions;
    }

    public Task<IReadOnlyList<InventoryTransaction>> Handle(
        GetAllInventoryTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        return _transactions.GetAllAsync(cancellationToken);
    }
}