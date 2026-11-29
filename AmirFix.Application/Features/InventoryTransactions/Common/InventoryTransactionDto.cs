namespace AmirFix.Application.Features.InventoryTransactions.Common
{
    public sealed record InventoryTransactionDto(
        Guid Id,
        Guid WarehouseId,
        Guid ProductId,
        InventoryTransactionType Type,
        decimal Quantity,
        decimal UnitPrice = 0,
        string? ReferenceType = null,
        Guid? ReferenceId = null,
        string? Description = null
        );
}
