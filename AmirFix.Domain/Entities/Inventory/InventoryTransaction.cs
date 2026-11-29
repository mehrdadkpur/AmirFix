using AmirFix.Domain.Entities.Catalog;

namespace AmirFix.Domain.Entities.Inventory;

public class InventoryTransaction : BaseEntity
{
    public Guid WarehouseId { get; private set; }
    public Guid ProductId { get; private set; }

    public InventoryTransactionType Type { get; private set; }

    public decimal Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public string? ReferenceType { get; private set; }
    public Guid? ReferenceId { get; private set; }

    public string? Description { get; private set; }

    private InventoryTransaction() { }

    public static InventoryTransaction Create(
        Guid warehouseId,
        Guid productId,
        InventoryTransactionType type,
        decimal quantity,
        decimal unitPrice = 0,
        string? referenceType = null,
        Guid? referenceId = null,
        string? description = null)
    {
        if (warehouseId == Guid.Empty)
            throw new ArgumentException(
                "Warehouse ID is required.",
                nameof(warehouseId));

        if (productId == Guid.Empty)
            throw new ArgumentException(
                "Product ID is required.",
                nameof(productId));

        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero.");

        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(
                nameof(unitPrice),
                "Unit price cannot be negative.");

        if (referenceId == Guid.Empty)
            throw new ArgumentException(
                "Reference ID cannot be empty.",
                nameof(referenceId));

        if (!string.IsNullOrWhiteSpace(referenceType) &&
            referenceId is null)
        {
            throw new ArgumentException(
                "Reference ID is required when ReferenceType is provided.");
        }

        if (referenceId is not null &&
            string.IsNullOrWhiteSpace(referenceType))
        {
            throw new ArgumentException(
                "ReferenceType is required when Reference ID is provided.");
        }

        var transaction = new InventoryTransaction
        {
            WarehouseId = warehouseId,
            ProductId = productId,
            Type = type,
            Quantity = quantity,
            UnitPrice = unitPrice,
            ReferenceType = Normalize(referenceType),
            ReferenceId = referenceId,
            Description = Normalize(description)
        };

        transaction.MarkAsCreated();

        return transaction;
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
