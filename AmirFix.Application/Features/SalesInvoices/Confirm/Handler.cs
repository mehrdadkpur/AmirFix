using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Inventory;
using AmirFix.Domain.Entities.Sales;
using MediatR;

namespace AmirFix.Application.Features.SalesInvoices.Confirm;

public sealed class ConfirmSalesInvoiceHandler : IRequestHandler<ConfirmSalesInvoiceCommand>
{
    private readonly IInventoryCostingService _costing;
    private readonly ISalesInvoiceRepository _invoices;
    private readonly ISalesInvoiceItemRepository _items;
    private readonly IStockRepository _stocks;
    private readonly IInventoryTransactionRepository _transactions;
    private readonly IReceivableRepository _receivables;
    private readonly IUnitOfWork _unitOfWork;

    public ConfirmSalesInvoiceHandler(ISalesInvoiceRepository invoices, ISalesInvoiceItemRepository items,
        IStockRepository stocks, IInventoryTransactionRepository transactions,
        IReceivableRepository receivables, IInventoryCostingService costing, IUnitOfWork unitOfWork)
    {
        _invoices = invoices;
        _items = items;
        _stocks = stocks;
        _transactions = transactions;
        _receivables = receivables;
        _costing = costing;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ConfirmSalesInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _invoices.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Sales invoice not found.");

        if (invoice.Status != SalesInvoiceStatus.Draft)
            throw new InvalidOperationException("Only draft invoices can be confirmed.");

        var lines = (await _items.GetAllAsync(cancellationToken))
            .Where(item => item.SalesInvoiceId == invoice.Id).ToList();

        if (lines.Count == 0) throw new InvalidOperationException("Invoice has no items.");

        var total = lines.Sum(item => item.TotalAmount);
        if (total < 0) throw new InvalidOperationException("Invoice total cannot be negative.");

        // Validate all stock balances before changing any tracked entity.
        var stockByProduct = new Dictionary<Guid, AmirFix.Domain.Entities.Inventory.Stock>();
        foreach (var line in lines)
        {
            if (stockByProduct.ContainsKey(line.ProductId))
                continue;

            var stock = await _stocks.GetByWarehouseAndProductAsync(invoice.WarehouseId, line.ProductId, cancellationToken);
            if (stock is null)
                throw new InsufficientStockException(invoice.WarehouseId, line.ProductId, 0, line.Quantity);
            stockByProduct.Add(line.ProductId, stock);
        }

        foreach (var group in lines.GroupBy(x => x.ProductId))
        {
            var stock = stockByProduct[group.Key];
            var required = group.Sum(x => x.Quantity);
            if (required > stock.Quantity)
                throw new InsufficientStockException(invoice.WarehouseId, group.Key, stock.Quantity, required);
        }

        foreach (var line in lines)
        {
            await _costing.ConsumeAsync(invoice.WarehouseId, line.ProductId, line.Quantity,
                "SalesInvoiceItem", line.Id, cancellationToken);
            stockByProduct[line.ProductId].Decrease(line.Quantity);
            await _transactions.AddAsync(
                InventoryTransaction.Create(invoice.WarehouseId, line.ProductId,
                    InventoryTransactionType.Sale, line.Quantity, line.UnitPrice,
                    "SalesInvoice", invoice.Id),
                cancellationToken);
        }

        await _receivables.AddAsync(
            Receivable.Create(invoice.CustomerId, total, invoice.InvoiceDate, $"فاکتور فروش {invoice.InvoiceNumber}"),
            cancellationToken);

        invoice.Confirm(total);
        _invoices.Update(invoice);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}