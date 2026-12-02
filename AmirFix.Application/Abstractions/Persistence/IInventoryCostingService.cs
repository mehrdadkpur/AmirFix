namespace AmirFix.Application.Abstractions.Persistence;

public sealed record InventoryCostSlice(decimal Quantity, decimal UnitCost, DateTime ReceivedAt);

public interface IInventoryCostingService
{
    Task ReceiveAsync(Guid warehouseId, Guid productId, decimal quantity, decimal unitCost,
        string sourceType, Guid? sourceId, CancellationToken cancellationToken, DateTime? receivedAt = null);
    Task<IReadOnlyList<InventoryCostSlice>> ConsumeAsync(Guid warehouseId, Guid productId,
        decimal quantity, string consumerType, Guid consumerId, CancellationToken cancellationToken);
    Task<IReadOnlyDictionary<Guid, decimal>> GetConsumptionTotalsAsync(string consumerType,
        IReadOnlyCollection<Guid> consumerIds, CancellationToken cancellationToken);
    Task<IReadOnlyList<InventoryCostValuation>> GetInventoryValuationAsync(CancellationToken cancellationToken);
    Task RestoreSalesReturnAsync(Guid salesInvoiceItemId, Guid warehouseId, Guid productId, decimal quantity,
        Guid returnTransactionId, CancellationToken cancellationToken);
}