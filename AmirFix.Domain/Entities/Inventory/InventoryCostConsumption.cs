namespace AmirFix.Domain.Entities.Inventory;

public sealed class InventoryCostConsumption : BaseEntity
{
    public Guid CostLayerId { get; private set; }
    public string ConsumerType { get; private set; } = null!;
    public Guid ConsumerId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal UnitCost { get; private set; }
    public decimal TotalCost { get; private set; }

    private InventoryCostConsumption() { }

    public static InventoryCostConsumption Create(Guid layerId, string consumerType, Guid consumerId,
        decimal quantity, decimal unitCost)
    {
        if (layerId == Guid.Empty || consumerId == Guid.Empty) throw new ArgumentException("Layer and consumer identifiers are required.");
        if (string.IsNullOrWhiteSpace(consumerType) || quantity <= 0 || unitCost < 0) throw new ArgumentException("Invalid FIFO consumption.");
        var entity = new InventoryCostConsumption { CostLayerId = layerId, ConsumerType = consumerType.Trim(),
            ConsumerId = consumerId, Quantity = quantity, UnitCost = unitCost, TotalCost = quantity * unitCost };
        entity.MarkAsCreated();
        return entity;
    }
}