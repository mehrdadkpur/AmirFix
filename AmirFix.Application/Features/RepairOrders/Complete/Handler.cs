using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.Complete;

public sealed class CompleteRepairOrderHandler : IRequestHandler<CompleteRepairOrderCommand> 
{ private readonly IRepairOrderRepository _orders; 
    private readonly IRepairPartRepository _parts; 
    private readonly IStockRepository _stocks; 
    private readonly IInventoryTransactionRepository _transactions; 
    private readonly IUnitOfWork _u; 
    public CompleteRepairOrderHandler(
        IRepairOrderRepository orders, 
        IRepairPartRepository parts, 
        IStockRepository stocks, 
        IInventoryTransactionRepository transactions,
        IUnitOfWork u
        ) 
    {
        _orders = orders; 
        _parts = parts; 
        _stocks = stocks; 
        _transactions = transactions; 
        _u = u; 
    } 
    public async Task Handle(CompleteRepairOrderCommand x, CancellationToken ct) 
    { 
        var order = await _orders.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Repair order not found."); 
        if (order.Status is RepairOrderStatus.Ready or RepairOrderStatus.Delivered) 
            throw new InvalidOperationException("Repair order is already completed."); 
        var parts = (await _parts.GetAllAsync(ct)).Where(p => p.RepairOrderId == order.Id).ToList(); 
        var stocks = await _stocks.GetAllAsync(ct); foreach (var part in parts) { var stock = stocks.FirstOrDefault(s => s.WarehouseId == x.WarehouseId && s.ProductId == part.ProductId) ?? throw new InvalidOperationException($"No stock exists for product {part.ProductId}."); stock.Decrease(part.Quantity); await _transactions.AddAsync(InventoryTransaction.Create(x.WarehouseId, part.ProductId, InventoryTransactionType.RepairConsumption, part.Quantity, part.UnitPrice, "RepairOrder", order.Id), ct); } order.SetStatus(RepairOrderStatus.Ready); _orders.Update(order); await _u.SaveChangesAsync(ct); } }
