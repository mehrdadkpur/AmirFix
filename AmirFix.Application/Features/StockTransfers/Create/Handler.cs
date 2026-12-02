using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.StockTransfers.Create;

public sealed class CreateStockTransferHandler
    : IRequestHandler<CreateStockTransferCommand, Guid>
{
    private readonly IInventoryCostingService _costing;
    private readonly IWarehouseRepository _warehouses;
    private readonly IProductRepository _products;
    private readonly IStockRepository _stocks;
    private readonly IInventoryTransactionRepository _transactions;
    private readonly IUnitOfWork _unitOfWork;

    public CreateStockTransferHandler(
        IWarehouseRepository warehouses,
        IProductRepository products,
        IStockRepository stocks,
        IInventoryTransactionRepository transactions,
        IInventoryCostingService costing,
        IUnitOfWork unitOfWork)
    {
        _warehouses = warehouses;
        _products = products;
        _stocks = stocks;
        _transactions = transactions;
        _costing = costing;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(
        CreateStockTransferCommand request,
        CancellationToken cancellationToken)
    {
        if (request.SourceWarehouseId == Guid.Empty)
            throw new ArgumentException("Source warehouse is required.");

        if (request.DestinationWarehouseId == Guid.Empty)
            throw new ArgumentException("Destination warehouse is required.");

        if (request.SourceWarehouseId == request.DestinationWarehouseId)
            throw new ArgumentException("Source and destination warehouses must be different.");

        if (request.ProductId == Guid.Empty)
            throw new ArgumentException("Product is required.");

        if (request.Quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(request.Quantity));

        var sourceWarehouse = await _warehouses.GetByIdAsync(
            request.SourceWarehouseId, cancellationToken)
            ?? throw new WarehouseNotFoundException(request.SourceWarehouseId);

        var destinationWarehouse = await _warehouses.GetByIdAsync(
            request.DestinationWarehouseId, cancellationToken)
            ?? throw new WarehouseNotFoundException(request.DestinationWarehouseId);

        if (!sourceWarehouse.IsActive || !destinationWarehouse.IsActive)
            throw new ArgumentException("Both warehouses must be active.");

        var product = await _products.GetByIdAsync(
            request.ProductId, cancellationToken)
            ?? throw new ProductNotFoundException(request.ProductId);

        if (!product.IsActive)
            throw new ArgumentException("The product is inactive.");

        var sourceStock = await _stocks.GetByWarehouseAndProductAsync(
            request.SourceWarehouseId, request.ProductId, cancellationToken);

        if (sourceStock is null || sourceStock.Quantity < request.Quantity)
        {
            throw new InsufficientStockException(
                request.SourceWarehouseId,
                request.ProductId,
                sourceStock?.Quantity ?? 0,
                request.Quantity);
        }

        var destinationStock = await _stocks.GetByWarehouseAndProductAsync(
            request.DestinationWarehouseId, request.ProductId, cancellationToken);

        if (destinationStock is null)
        {
            destinationStock = Stock.Create(
                request.DestinationWarehouseId,
                request.ProductId);

            await _stocks.AddAsync(destinationStock, cancellationToken);
        }

        var transferId = Guid.NewGuid();
        var costSlices = await _costing.ConsumeAsync(request.SourceWarehouseId, request.ProductId,
            request.Quantity, "StockTransfer", transferId, cancellationToken);
        foreach (var slice in costSlices)
            await _costing.ReceiveAsync(request.DestinationWarehouseId, request.ProductId,
                slice.Quantity, slice.UnitCost, "StockTransfer", transferId, cancellationToken, slice.ReceivedAt);

        sourceStock.Decrease(request.Quantity);
        destinationStock.Increase(request.Quantity);

        var description = string.IsNullOrWhiteSpace(request.Description)
            ? null
            : request.Description.Trim();

        var transferOut = InventoryTransaction.Create(
            request.SourceWarehouseId,
            request.ProductId,
            InventoryTransactionType.TransferOut,
            request.Quantity,
            referenceType: "StockTransfer",
            referenceId: transferId,
            description: description);

        var transferIn = InventoryTransaction.Create(
            request.DestinationWarehouseId,
            request.ProductId,
            InventoryTransactionType.TransferIn,
            request.Quantity,
            referenceType: "StockTransfer",
            referenceId: transferId,
            description: description);

        await _transactions.AddAsync(transferOut, cancellationToken);
        await _transactions.AddAsync(transferIn, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return transferId;
    }
}