using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.Stocks.GetReport;

public sealed record GetStockReportQuery(
    Guid? WarehouseId = null,
    Guid? ProductId = null,
    bool BelowMinimumOnly = false) : IRequest<IReadOnlyList<Stock>>;
