namespace AmirFix.Application.Abstractions.Persistence;

public sealed record InventoryCostSlice(decimal Quantity, decimal UnitCost);

public interface IInventoryCostingService
{
    Task ReceiveAsync(Guid warehouseId, Guid productId, decimal quantity, decimal unitCost,
        string sourceType, Guid? sourceId, CancellationToken cancellationToken);
    Task<IReadOnlyList<InventoryCostSlice>> ConsumeAsync(Guid warehouseId, Guid productId,
        decimal quantity, string consumerType, Guid consumerId, CancellationToken cancellationToken);
}