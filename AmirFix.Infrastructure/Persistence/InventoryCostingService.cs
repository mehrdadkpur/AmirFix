using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using AmirFix.Domain.Entities.Sales;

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

    public async Task<IReadOnlyDictionary<Guid, decimal>> GetConsumptionTotalsAsync(string consumerType,
        IReadOnlyCollection<Guid> consumerIds, CancellationToken cancellationToken)
    {
        if (consumerIds.Count == 0) return new Dictionary<Guid, decimal>();
        return await _db.InventoryCostConsumptions
            .Where(x => x.ConsumerType == consumerType && consumerIds.Contains(x.ConsumerId))
            .GroupBy(x => x.ConsumerId)
            .Select(group => new { Id = group.Key, Total = group.Sum(x => x.TotalCost) })
            .ToDictionaryAsync(x => x.Id, x => x.Total, cancellationToken);
    }

    public async Task<IReadOnlyList<InventoryCostValuation>> GetInventoryValuationAsync(CancellationToken cancellationToken)
    {
        return await _db.InventoryCostLayers
            .Where(x => x.RemainingQuantity > 0)
            .GroupBy(x => new { x.WarehouseId, x.ProductId })
            .Select(group => new InventoryCostValuation(
                group.Key.WarehouseId,
                group.Key.ProductId,
                group.Sum(x => x.RemainingQuantity),
                group.Sum(x => x.RemainingQuantity * x.UnitCost)))
            .ToListAsync(cancellationToken);
    }
    public async Task RestoreSalesReturnAsync(Guid salesInvoiceItemId, Guid warehouseId, Guid productId,
        decimal quantity, Guid returnTransactionId, CancellationToken cancellationToken)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));

        var saleItem = await _db.SalesInvoiceItems
            .Join(_db.SalesInvoices, item => item.SalesInvoiceId, invoice => invoice.Id,
                (item, invoice) => new { Item = item, Invoice = invoice })
            .Where(x => x.Item.Id == salesInvoiceItemId)
            .Select(x => new
            {
                x.Item.Id,
                x.Item.ProductId,
                x.Item.Quantity,
                x.Invoice.WarehouseId,
                x.Invoice.Status
            })
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("Original confirmed sales invoice item was not found.");

        if (saleItem.Status != SalesInvoiceStatus.Confirmed ||
            saleItem.WarehouseId != warehouseId || saleItem.ProductId != productId)
            throw new InvalidOperationException("Customer return must reference an item from a confirmed sale in the same warehouse and product.");

        var previouslyReturned = await _db.InventoryTransactions
            .Where(x => x.Type == InventoryTransactionType.CustomerReturn &&
                        x.ReferenceType == "SalesInvoiceItem" &&
                        x.ReferenceId == salesInvoiceItemId)
            .SumAsync(x => (decimal?)x.Quantity, cancellationToken) ?? 0m;

        if (previouslyReturned + quantity > saleItem.Quantity)
            throw new InvalidOperationException("Returned quantity cannot exceed the original sold quantity.");

        var allocations = await (
            from consumption in _db.InventoryCostConsumptions
            join layer in _db.InventoryCostLayers on consumption.CostLayerId equals layer.Id
            where consumption.ConsumerType == "SalesInvoiceItem" &&
                  consumption.ConsumerId == salesInvoiceItemId
            orderby layer.CreatedAt descending, layer.Id descending, consumption.CreatedAt descending
            select new
            {
                consumption.Quantity,
                layer.UnitCost,
                layer.CreatedAt
            }).ToListAsync(cancellationToken);

        var allocatedQuantity = allocations.Sum(x => x.Quantity);
        if (allocatedQuantity < saleItem.Quantity || allocations.Count == 0)
            throw new InvalidOperationException("Original FIFO cost allocations are incomplete; customer return cannot be costed safely.");

        var remaining = quantity;
        var alreadyReturnedToAllocate = previouslyReturned;
        foreach (var allocation in allocations)
        {
            if (remaining <= 0) break;

            var previouslyRestoredFromThisSlice = Math.Min(alreadyReturnedToAllocate, allocation.Quantity);
            alreadyReturnedToAllocate -= previouslyRestoredFromThisSlice;
            var sliceAvailable = allocation.Quantity - previouslyRestoredFromThisSlice;
            if (sliceAvailable <= 0) continue;

            var restoreQuantity = Math.Min(remaining, sliceAvailable);
            await _db.InventoryCostLayers.AddAsync(
                InventoryCostLayer.Create(warehouseId, productId, restoreQuantity, allocation.UnitCost,
                    "CustomerReturn", returnTransactionId, allocation.CreatedAt),
                cancellationToken);
            remaining -= restoreQuantity;
        }

        if (remaining > 0)
            throw new InvalidOperationException("Original FIFO allocations could not cover the returned quantity.");
    }
}