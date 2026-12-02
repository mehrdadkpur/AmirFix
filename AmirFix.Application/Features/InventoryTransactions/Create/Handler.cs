
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Application.Features.Inventory.Transactions.Create;
using AmirFix.Application.Features.InventoryTransactions.Common;
using AmirFix.Domain.Entities.Inventory;
using MediatR;

namespace AmirFix.Application.Features.InventoryTransactions.Create;

public sealed class CreateInventoryTransactionHandler : IRequestHandler<CreateInventoryTransactionCommand, InventoryTransactionDto>
{

        private readonly IInventoryCostingService _costing;
    private readonly IInventoryTransactionRepository _transactionRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IProductRepository _productRepository;
    private readonly IStockRepository _stockRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInventoryTransactionHandler(
        IInventoryTransactionRepository transactionRepository,
        IWarehouseRepository warehouseRepository,
        IProductRepository productRepository,
        IStockRepository stockRepository,
        IInventoryCostingService costing,
        IUnitOfWork unitOfWork)
    {
        _transactionRepository = transactionRepository;
        _warehouseRepository = warehouseRepository;
        _productRepository = productRepository;
        _stockRepository = stockRepository;
        _costing = costing;
        _unitOfWork = unitOfWork;
    }

    public async Task<InventoryTransactionDto> Handle(
        CreateInventoryTransactionCommand request,
        CancellationToken cancellationToken)
    {
        var direction = GetDirection(request.Type);

        var warehouse = await _warehouseRepository.GetByIdAsync(
            request.WarehouseId,
            cancellationToken);

        if (warehouse is null)
            throw new WarehouseNotFoundException(request.WarehouseId);

        var product = await _productRepository.GetByIdAsync(
            request.ProductId,
            cancellationToken);

        if (product is null)
            throw new ProductNotFoundException(request.ProductId);

        var stock = await _stockRepository.GetByWarehouseAndProductAsync(
            request.WarehouseId,
            request.ProductId,
            cancellationToken);

        if (stock is null)
        {
            if (direction == StockDirection.Outbound)
            {
                throw new InsufficientStockException(
                    request.WarehouseId,
                    request.ProductId,
                    availableQuantity: 0,
                    requestedQuantity: request.Quantity);
            }

            stock = Stock.Create(
                request.WarehouseId,
                request.ProductId);

            await _stockRepository.AddAsync(stock, cancellationToken);
        }

        if (direction == StockDirection.Inbound)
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
                    availableQuantity: stock.Quantity,
                    requestedQuantity: request.Quantity);
            }

            stock.Decrease(request.Quantity);
        }

        var transaction = InventoryTransaction.Create(
            request.WarehouseId,
            request.ProductId,
            request.Type,
            request.Quantity,
            request.UnitPrice,
            request.ReferenceType,
            request.ReferenceId,
            request.Description);

        if (request.Type == InventoryTransactionType.CustomerReturn)
        {
            if (!string.Equals(request.ReferenceType, "SalesInvoiceItem", StringComparison.OrdinalIgnoreCase) ||
                request.ReferenceId is not Guid originalSalesItemId)
                throw new ArgumentException("Customer returns must reference the original SalesInvoiceItem so FIFO cost can be reversed safely.");

            await _costing.RestoreSalesReturnAsync(originalSalesItemId, request.WarehouseId, request.ProductId,
                request.Quantity, transaction.Id, cancellationToken);
        }
        else if (direction == StockDirection.Inbound)
        {
            await _costing.ReceiveAsync(request.WarehouseId, request.ProductId, request.Quantity,
                request.UnitPrice, request.Type.ToString(), transaction.Id, cancellationToken);
        }
        else
        {
            await _costing.ConsumeAsync(request.WarehouseId, request.ProductId, request.Quantity,
                request.Type.ToString(), transaction.Id, cancellationToken);
        }

        await _transactionRepository.AddAsync(
            transaction,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return transaction.ToDto();
    }

    private static StockDirection GetDirection(
        InventoryTransactionType type)
    {
        return type switch
        {
            InventoryTransactionType.Purchase
                or InventoryTransactionType.CustomerReturn
                or InventoryTransactionType.AdjustmentIncrease
                => StockDirection.Inbound,

            InventoryTransactionType.Sale
                or InventoryTransactionType.RepairConsumption
                or InventoryTransactionType.AdjustmentDecrease
                or InventoryTransactionType.SupplierReturn
                => StockDirection.Outbound,

            InventoryTransactionType.TransferIn
                or InventoryTransactionType.TransferOut
                => throw new ArgumentException(
                    "Stock transfers must use the stock transfer workflow.",
                    nameof(type)),

            _ => throw new ArgumentOutOfRangeException(
                nameof(type),
                type,
                "Unsupported inventory transaction type.")
        };
    }

    private enum StockDirection
    {
        Inbound,
        Outbound
    }
}
