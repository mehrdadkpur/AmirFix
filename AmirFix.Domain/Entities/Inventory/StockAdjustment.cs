namespace AmirFix.Domain.Entities.Inventory;

public class StockAdjustment : BaseEntity
{

    public Guid WarehouseId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal Quantity { get; private set; }
    public bool IsIncrease { get; private set; }
    public string? Reason { get; private set; }
    private StockAdjustment() { }
    public static StockAdjustment Create(Guid warehouse, Guid product, decimal quantity, bool increase, string? reason = null) => new() { WarehouseId = warehouse, ProductId = product, Quantity = quantity, IsIncrease = increase, Reason = reason };

}