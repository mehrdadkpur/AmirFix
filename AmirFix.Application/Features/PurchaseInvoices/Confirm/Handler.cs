using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Inventory;
using AmirFix.Domain.Entities.Purchase;
using MediatR;

namespace AmirFix.Application.Features.PurchaseInvoices.Confirm;

public sealed class ConfirmPurchaseInvoiceHandler
    : IRequestHandler<ConfirmPurchaseInvoiceCommand>
{
    private readonly IInventoryCostingService _costing;
    private readonly IPurchaseInvoiceRepository _invoices;
    private readonly IPurchaseInvoiceItemRepository _items;
    private readonly IStockRepository _stocks;
    private readonly IInventoryTransactionRepository _transactions;
    private readonly IPayableRepository _payables;
    private readonly IUnitOfWork _unitOfWork;

    public ConfirmPurchaseInvoiceHandler(
        IPurchaseInvoiceRepository invoices,
        IPurchaseInvoiceItemRepository items,
        IStockRepository stocks,
        IInventoryTransactionRepository transactions,
        IPayableRepository payables,
        IInventoryCostingService costing,
        IUnitOfWork unitOfWork)
    {
        _invoices = invoices;
        _items = items;
        _stocks = stocks;
        _transactions = transactions;
        _payables = payables;
        _costing = costing;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        ConfirmPurchaseInvoiceCommand request,
        CancellationToken cancellationToken)
    {
        var invoice = await _invoices.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase invoice not found.");

        if (invoice.Status != PurchaseInvoiceStatus.Draft)
            throw new InvalidOperationException("Only draft invoices can be confirmed.");

        var lines = await _items.GetByInvoiceIdAsync(invoice.Id, cancellationToken);

        if (lines.Count == 0)
            throw new InvalidOperationException("Invoice has no items.");

        var total = lines.Sum(item => item.TotalAmount);

        foreach (var line in lines)
        {
            var stock = await _stocks.GetByWarehouseAndProductAsync(
                invoice.WarehouseId,
                line.ProductId,
                cancellationToken);

            if (stock is null)
            {
                stock = Stock.Create(invoice.WarehouseId, line.ProductId);
                await _stocks.AddAsync(stock, cancellationToken);
            }

            stock.Increase(line.Quantity);

            var transaction = InventoryTransaction.Create(
                invoice.WarehouseId,
                line.ProductId,
                InventoryTransactionType.Purchase,
                line.Quantity,
                line.UnitPrice,
                "PurchaseInvoice",
                invoice.Id);

            await _transactions.AddAsync(transaction, cancellationToken);
            var unitCost = line.TotalAmount / line.Quantity;
            await _costing.ReceiveAsync(invoice.WarehouseId, line.ProductId, line.Quantity,
                unitCost, "PurchaseInvoice", line.Id, cancellationToken);
        }

        await _payables.AddAsync(
            Payable.Create(invoice.SupplierId, total, invoice.InvoiceDate, invoice.Notes),
            cancellationToken);

        invoice.Confirm(total);
        _invoices.Update(invoice);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
