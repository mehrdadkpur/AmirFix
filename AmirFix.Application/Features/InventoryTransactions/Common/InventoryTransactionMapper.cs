using AmirFix.Domain.Entities.Inventory;

namespace AmirFix.Application.Features.InventoryTransactions.Common
{
    public static class InventoryTransactionMapper
    {
        public static InventoryTransactionDto ToDto(this InventoryTransaction inventoryTransaction)
        {
            return new InventoryTransactionDto(
                inventoryTransaction.Id,
                inventoryTransaction.WarehouseId,
                inventoryTransaction.ProductId,
                inventoryTransaction.Type,
                inventoryTransaction.Quantity,
                inventoryTransaction.UnitPrice,
                inventoryTransaction.ReferenceType,
                inventoryTransaction.ReferenceId,
                inventoryTransaction.Description
                );
        }
    }
}
