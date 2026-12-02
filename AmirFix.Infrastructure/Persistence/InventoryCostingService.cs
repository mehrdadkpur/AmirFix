using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;

namespace AmirFix.Infrastructure.Persistence;

public sealed class InventoryCostingService : IInventoryCostingService
{
    private readonly AmirFixDbContext _db;
    public InventoryCostingService(AmirFixDbContext db) => _db = db;

    public async Task ReceiveAsync(Guid warehouseId, Guid productId, decimal quantity, decimal unitCost,
        string sourceType, Guid? sourceId, CancellationToken cancellationToken, DateTime? receivedAt = null)
    {
        await _db.InventoryCostLayers.AddAsync(
            InventoryCostLayer.Create(warehouseId, productId, quantity, unitCost, sourceType, sourceId, receivedAt),
            cancellationToken);
    }

    public async Task<IReadOnlyList<InventoryCostSlice>> ConsumeAsync(Guid warehouseId, Guid productId,
        decimal quantity, string consumerType, Guid consumerId, CancellationToken cancellationToken)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        var layers = (await _db.InventoryCostLayers
            .Where(x => x.WarehouseId == warehouseId && x.ProductId == productId && x.RemainingQuantity > 0)
            .OrderBy(x => x.CreatedAt).ThenBy(x => x.Id).ToListAsync(cancellationToken))
            .Where(x => x.RemainingQuantity > 0)
            .ToList();
        var available = layers.Sum(x => x.RemainingQuantity);
        if (available < quantity)
            throw new InvalidOperationException($"FIFO cost layers are insufficient for product {productId} in warehouse {warehouseId}. Layer quantity: {available}, requested: {quantity}.");

        var remaining = quantity;
        var slices = new List<InventoryCostSlice>();
        foreach (var layer in layers)
        {
            if (remaining <= 0) break;
            var take = Math.Min(remaining, layer.RemainingQuantity);
            layer.Consume(take);
            await _db.InventoryCostConsumptions.AddAsync(
                InventoryCostConsumption.Create(layer.Id, consumerType, consumerId, take, layer.UnitCost),
                cancellationToken);
            slices.Add(new InventoryCostSlice(take, layer.UnitCost, layer.CreatedAt));
            remaining -= take;
        }
        return slices;
    }
}