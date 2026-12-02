namespace AmirFix.Domain.Entities.Inventory;

public sealed class InventoryCostLayer : BaseEntity
{
    public Guid WarehouseId { get; private set; }
    public Guid ProductId { get; private set; }
    public string SourceType { get; private set; } = null!;
    public Guid? SourceId { get; private set; }
    public decimal ReceivedQuantity { get; private set; }
    public decimal RemainingQuantity { get; private set; }
    public decimal UnitCost { get; private set; }

    private InventoryCostLayer() { }

    public static InventoryCostLayer Create(Guid warehouseId, Guid productId, decimal quantity,
        decimal unitCost, string sourceType, Guid? sourceId = null, DateTime? receivedAt = null)
    {
        if (warehouseId == Guid.Empty || productId == Guid.Empty) throw new ArgumentException("Warehouse and product are required.");
        if (quantity <= 0 || unitCost < 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (string.IsNullOrWhiteSpace(sourceType)) throw new ArgumentException("Source type is required.");
        var entity = new InventoryCostLayer { WarehouseId = warehouseId, ProductId = productId,
            ReceivedQuantity = quantity, RemainingQuantity = quantity, UnitCost = unitCost,
            SourceType = sourceType.Trim(), SourceId = sourceId };
        entity.MarkAsCreated();
        if (receivedAt.HasValue) entity.CreatedAt = receivedAt.Value;
        return entity;
    }

    public void Consume(decimal quantity)
    {
        if (quantity <= 0 || quantity > RemainingQuantity) throw new InvalidOperationException("Invalid FIFO layer consumption.");
        RemainingQuantity -= quantity;
        MarkAsUpdated();
    }
}