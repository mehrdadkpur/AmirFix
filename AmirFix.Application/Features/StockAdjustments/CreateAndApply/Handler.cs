using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.StockAdjustments.CreateAndApply;

public sealed class CreateAndApplyStockAdjustmentHandler
    : IRequestHandler<CreateAndApplyStockAdjustmentCommand, Guid>
{
    private readonly IStockAdjustmentRepository _adjustments;
    private readonly IStockRepository _stocks;
    private readonly IInventoryTransactionRepository _transactions;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAndApplyStockAdjustmentHandler(
        IStockAdjustmentRepository adjustments,
        IStockRepository stocks,
        IInventoryTransactionRepository transactions,
        IUnitOfWork unitOfWork)
    {
        _adjustments = adjustments;
        _stocks = stocks;
        _transactions = transactions;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(
        CreateAndApplyStockAdjustmentCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(request.Quantity));

        var stock = await _stocks.GetByWarehouseAndProductAsync(
            request.WarehouseId,
            request.ProductId,
            cancellationToken);

        if (stock is null)
        {
            if (!request.IsIncrease)
            {
                throw new InsufficientStockException(
                    request.WarehouseId,
                    request.ProductId,
                    availableQuantity: 0,
                    requestedQuantity: request.Quantity);
            }

            stock = Stock.Create(request.WarehouseId, request.ProductId);
            await _stocks.AddAsync(stock, cancellationToken);
        }

        if (request.IsIncrease)
        {
            stock.Increase(request.Quantity);
        }
        else
        {
            if (request.Quantity > stock.Quantity)
            {
                throw new InsufficientStockException(
                    request.WarehouseId,
                    request.ProductId,
                    stock.Quantity,
                    request.Quantity);
            }

            stock.Decrease(request.Quantity);
        }

        var adjustment = StockAdjustment.Create(
            request.WarehouseId,
            request.ProductId,
            request.Quantity,
            request.IsIncrease,
            request.Reason);

        await _adjustments.AddAsync(adjustment, cancellationToken);

        var transactionType = request.IsIncrease
            ? InventoryTransactionType.AdjustmentIncrease
            : InventoryTransactionType.AdjustmentDecrease;

        var transaction = InventoryTransaction.Create(
            request.WarehouseId,
            request.ProductId,
            transactionType,
            request.Quantity,
            0,
            "StockAdjustment",
            adjustment.Id,
            request.Reason);

        await _transactions.AddAsync(transaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return adjustment.Id;
    }
}