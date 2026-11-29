using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.InventoryTransactions.GetReport;

public sealed class GetInventoryTransactionReportHandler
    : IRequestHandler<GetInventoryTransactionReportQuery, IReadOnlyList<InventoryTransaction>>
{
    private readonly IInventoryTransactionRepository _repository;

    public GetInventoryTransactionReportHandler(IInventoryTransactionRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<InventoryTransaction>> Handle(
        GetInventoryTransactionReportQuery request,
        CancellationToken cancellationToken)
    {
        if (request.WarehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse ID cannot be empty.", nameof(request.WarehouseId));

        if (request.ProductId == Guid.Empty)
            throw new ArgumentException("Product ID cannot be empty.", nameof(request.ProductId));

        if (request.Type.HasValue && !Enum.IsDefined(request.Type.Value))
            throw new ArgumentOutOfRangeException(nameof(request.Type), "Unknown inventory transaction type.");

        if (request.From.HasValue && request.To.HasValue && request.From.Value > request.To.Value)
            throw new ArgumentException("The start date must be earlier than or equal to the end date.");

        return _repository.GetReportAsync(
            request.WarehouseId,
            request.ProductId,
            request.Type,
            request.From,
            request.To,
            cancellationToken);
    }
}
