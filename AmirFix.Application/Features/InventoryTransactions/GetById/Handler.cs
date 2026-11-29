using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.InventoryTransactions.GetById;

public sealed class GetInventoryTransactionByIdHandler
    : IRequestHandler<GetInventoryTransactionByIdQuery, InventoryTransaction?>
{
    private readonly IInventoryTransactionRepository _repository;

    public GetInventoryTransactionByIdHandler(IInventoryTransactionRepository repository)
    {
        _repository = repository;
    }

    public Task<InventoryTransaction?> Handle(
        GetInventoryTransactionByIdQuery request,
        CancellationToken cancellationToken)
    {
        return _repository.GetByIdAsync(request.Id, cancellationToken);
    }
}