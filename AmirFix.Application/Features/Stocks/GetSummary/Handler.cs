using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Application.Abstractions.Persistence;
using MediatR;

namespace AmirFix.Application.Features.Stocks.GetSummary;

public sealed class GetStockSummaryHandler : IRequestHandler<GetStockSummaryQuery, StockSummaryDto>
{
    private readonly IStockRepository _stocks;
    private readonly IInventoryCostingService _costing;

    public GetStockSummaryHandler(IStockRepository stocks, IInventoryCostingService costing)
    {
        _stocks = stocks;
        _costing = costing;
    }

    public async Task<StockSummaryDto> Handle(GetStockSummaryQuery request, CancellationToken cancellationToken)
    {
        var stocks = await _stocks.GetReportAsync(null, null, false, cancellationToken);

        var valuation = await _costing.GetInventoryValuationAsync(cancellationToken);
        var fifoValues = valuation.ToDictionary(x => (x.WarehouseId, x.ProductId), x => x.Value);

        var alerts = stocks
            .Where(x => x.Quantity <= 0 || (x.MinimumQuantity > 0 && x.Quantity <= x.MinimumQuantity))
            .Select(x => new StockAlertItemDto(
                x.Id,
                x.WarehouseId,
                x.ProductId,
                x.Warehouse?.Name ?? "انبار نامشخص",
                x.Product?.Name ?? "کالای نامشخص",
                x.Product?.Code ?? "—",
                x.Quantity,
                x.MinimumQuantity,
                Math.Max(0, x.MinimumQuantity - x.Quantity),
                x.Product?.PurchasePrice ?? 0,
                x.Quantity * (x.Product?.PurchasePrice ?? 0),
                fifoValues.GetValueOrDefault((x.WarehouseId, x.ProductId)),
                x.Quantity <= 0))
            .OrderByDescending(x => x.IsOutOfStock)
            .ThenBy(x => x.Quantity - x.MinimumQuantity)
            .ThenBy(x => x.ProductName)
            .ToList();

        return new StockSummaryDto(
            stocks.Count,
            stocks.Count(x => x.Quantity > 0 && x.MinimumQuantity > 0 && x.Quantity <= x.MinimumQuantity),
            stocks.Count(x => x.Quantity <= 0),
            stocks.Sum(x => x.Quantity),
            stocks.Sum(x => x.Quantity * (x.Product?.PurchasePrice ?? 0)),
            valuation.Sum(x => x.Value),
            alerts);
    }
}
