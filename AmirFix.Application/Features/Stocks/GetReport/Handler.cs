using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.Stocks.GetReport;

public sealed class GetStockReportHandler
    : IRequestHandler<GetStockReportQuery, IReadOnlyList<Stock>>
{
    private readonly IStockRepository _repository;

    public GetStockReportHandler(IStockRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Stock>> Handle(
        GetStockReportQuery request,
        CancellationToken cancellationToken)
    {
        if (request.WarehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse ID cannot be empty.", nameof(request.WarehouseId));

        if (request.ProductId == Guid.Empty)
            throw new ArgumentException("Product ID cannot be empty.", nameof(request.ProductId));

        return _repository.GetReportAsync(
            request.WarehouseId,
            request.ProductId,
            request.BelowMinimumOnly,
            cancellationToken);
    }
}
