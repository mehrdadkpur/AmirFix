
using AmirFix.Application.Features.InventoryTransactions.Common;
using MediatR;

namespace AmirFix.Application.Features.Inventory.Transactions.Create;

public sealed record CreateInventoryTransactionCommand(
    Guid WarehouseId,
    Guid ProductId,
    InventoryTransactionType Type,
    decimal Quantity,
    decimal UnitPrice = 0,
    string? ReferenceType = null,
    Guid? ReferenceId = null,
    string? Description = null) : IRequest<InventoryTransactionDto>;
