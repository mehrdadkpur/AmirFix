using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.InventoryTransactions.GetReport;

public sealed record GetInventoryTransactionReportQuery(
    Guid? WarehouseId = null,
    Guid? ProductId = null,
    InventoryTransactionType? Type = null,
    DateTime? From = null,
    DateTime? To = null) : IRequest<IReadOnlyList<InventoryTransaction>>;
