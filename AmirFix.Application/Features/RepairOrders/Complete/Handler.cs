using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.RepairOrders.Complete;

public sealed class CompleteRepairOrderHandler
    : IRequestHandler<CompleteRepairOrderCommand>
{
    private readonly IRepairOrderRepository _orders;
    private readonly IRepairPartRepository _parts;
    private readonly IStockRepository _stocks;
    private readonly IInventoryTransactionRepository _transactions;
    private readonly IUnitOfWork _unitOfWork;

    public CompleteRepairOrderHandler(
        IRepairOrderRepository orders,
        IRepairPartRepository parts,
        IStockRepository stocks,
        IInventoryTransactionRepository transactions,
        IUnitOfWork unitOfWork)
    {
        _orders = orders;
        _parts = parts;
        _stocks = stocks;
        _transactions = transactions;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        CompleteRepairOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _orders.GetByIdAsync(
            request.Id,
            cancellationToken)
            ?? throw new KeyNotFoundException("Repair order not found.");

        if (order.Status is RepairOrderStatus.Ready
            or RepairOrderStatus.Delivered
            or RepairOrderStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "This repair order cannot be completed in its current status.");
        }

        var parts = (await _parts.GetAllAsync(cancellationToken))
            .Where(part => part.RepairOrderId == order.Id)
            .ToList();

        foreach (var part in parts)
        {
            var stock = await _stocks.GetByWarehouseAndProductAsync(
                request.WarehouseId,
                part.ProductId,
                cancellationToken);

            if (stock is null || part.Quantity > stock.Quantity)
            {
                throw new InsufficientStockException(
                    request.WarehouseId,
                    part.ProductId,
                    stock?.Quantity ?? 0,
                    part.Quantity);
            }

            stock.Decrease(part.Quantity);

            var transaction = InventoryTransaction.Create(
                request.WarehouseId,
                part.ProductId,
                InventoryTransactionType.RepairConsumption,
                part.Quantity,
                part.UnitPrice,
                "RepairOrder",
                order.Id);

            await _transactions.AddAsync(transaction, cancellationToken);
        }

        order.SetStatus(RepairOrderStatus.Ready);
        _orders.Update(order);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}