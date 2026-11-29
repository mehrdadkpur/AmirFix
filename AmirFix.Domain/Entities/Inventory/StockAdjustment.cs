namespace AmirFix.Domain.Entities.Inventory;

public class StockAdjustment : BaseEntity
{
    public Guid WarehouseId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal Quantity { get; private set; }
    public bool IsIncrease { get; private set; }
    public string? Reason { get; private set; }

    private StockAdjustment() { }

    public static StockAdjustment Create(
        Guid warehouseId,
        Guid productId,
        decimal quantity,
        bool isIncrease,
        string? reason = null)
    {
        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse ID is required.", nameof(warehouseId));

        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID is required.", nameof(productId));

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

        var adjustment = new StockAdjustment
        {
            WarehouseId = warehouseId,
            ProductId = productId,
            Quantity = quantity,
            IsIncrease = isIncrease,
            Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim()
        };

        adjustment.MarkAsCreated();
        return adjustment;
    }
}