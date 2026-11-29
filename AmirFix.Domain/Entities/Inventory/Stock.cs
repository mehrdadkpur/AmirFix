
using AmirFix.Domain.Entities.Catalog;

namespace AmirFix.Domain.Entities.Inventory;

public class Stock : BaseEntity
{
    public Guid WarehouseId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal MinimumQuantity { get; private set; }

    public byte[] RowVersion { get; private set; } = null!;
    public Warehouse Warehouse { get; private set; }
    public Product Product { get; private set; }

    private Stock() { }

    private Stock(
        Guid warehouseId,
        Guid productId,
        decimal quantity,
        decimal minimumQuantity)
    {
        WarehouseId = warehouseId;
        ProductId = productId;
        Quantity = quantity;
        MinimumQuantity = minimumQuantity;
    }

    public static Stock Create(
        Guid warehouseId,
        Guid productId,
        decimal quantity = 0,
        decimal minimumQuantity = 0)
    {
        if (warehouseId == Guid.Empty)
            throw new ArgumentException(
                "Warehouse ID is required.",
                nameof(warehouseId));

        if (productId == Guid.Empty)
            throw new ArgumentException(
                "Product ID is required.",
                nameof(productId));

        ValidateNonNegative(quantity, nameof(quantity));
        ValidateNonNegative(minimumQuantity, nameof(minimumQuantity));

        var stock = new Stock(
            warehouseId,
            productId,
            quantity,
            minimumQuantity);

        stock.MarkAsCreated();

        return stock;
    }

    public void SetMinimumQuantity(decimal value)
    {
        ValidateNonNegative(value, nameof(value));

        if (MinimumQuantity == value)
            return;

        MinimumQuantity = value;
        MarkAsUpdated();
    }

    public void Increase(decimal value)
    {
        ValidatePositive(value, nameof(value));

        Quantity += value;
        MarkAsUpdated();
    }

    public void Decrease(decimal value)
    {
        ValidatePositive(value, nameof(value));

        if (value > Quantity)
            throw new InvalidOperationException(
                "Insufficient stock.");

        Quantity -= value;
        MarkAsUpdated();
    }

    private static void ValidateNonNegative(
        decimal value,
        string paramName)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(
                paramName,
                "Value cannot be negative.");
    }

    private static void ValidatePositive(
        decimal value,
        string paramName)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(
                paramName,
                "Value must be greater than zero.");
    }
}
