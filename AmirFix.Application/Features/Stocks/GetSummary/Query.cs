using MediatR;

namespace AmirFix.Application.Features.Stocks.GetSummary;

public sealed record StockAlertItemDto(
    Guid StockId,
    Guid WarehouseId,
    Guid ProductId,
    string WarehouseName,
    string ProductName,
    string ProductCode,
    decimal Quantity,
    decimal MinimumQuantity,
    decimal SuggestedReplenishmentQuantity,
    decimal CurrentPurchasePrice,
    decimal EstimatedStockValue,
    decimal FifoStockValue,
    bool IsOutOfStock);

public sealed record StockSummaryDto(
    int StockItemCount,
    int LowStockCount,
    int OutOfStockCount,
    decimal TotalQuantity,
    decimal EstimatedInventoryValue,
    decimal FifoInventoryValue,
    IReadOnlyList<StockAlertItemDto> Alerts);

public sealed record GetStockSummaryQuery : IRequest<StockSummaryDto>;
