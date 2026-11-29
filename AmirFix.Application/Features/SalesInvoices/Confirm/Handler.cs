using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Inventory;
using AmirFix.Domain.Entities.Sales;
using MediatR;

namespace AmirFix.Application.Features.SalesInvoices.Confirm;

public sealed class ConfirmSalesInvoiceHandler
    : IRequestHandler<ConfirmSalesInvoiceCommand>
{
    private readonly ISalesInvoiceRepository _invoices;
    private readonly ISalesInvoiceItemRepository _items;
    private readonly IStockRepository _stocks;
    private readonly IInventoryTransactionRepository _transactions;
    private readonly IReceivableRepository _receivables;
    private readonly IUnitOfWork _unitOfWork;

    public ConfirmSalesInvoiceHandler(
        ISalesInvoiceRepository invoices,
        ISalesInvoiceItemRepository items,
        IStockRepository stocks,
        IInventoryTransactionRepository transactions,
        IReceivableRepository receivables,
        IUnitOfWork unitOfWork)
    {
        _invoices = invoices;
        _items = items;
        _stocks = stocks;
        _transactions = transactions;
        _receivables = receivables;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        ConfirmSalesInvoiceCommand request,
        CancellationToken cancellationToken)
    {
        var invoice = await _invoices.GetByIdAsync(
            request.Id,
            cancellationToken)
            ?? throw new KeyNotFoundException("Sales invoice not found.");

        if (invoice.Status != SalesInvoiceStatus.Draft)
            throw new InvalidOperationException(
                "Only draft invoices can be confirmed.");

        var lines = (await _items.GetAllAsync(cancellationToken))
            .Where(item => item.SalesInvoiceId == invoice.Id)
            .ToList();

        if (lines.Count == 0)
            throw new InvalidOperationException("Invoice has no items.");

        var total = lines.Sum(item => item.TotalAmount);

        foreach (var line in lines)
        {
            var stock = await _stocks.GetByWarehouseAndProductAsync(
                invoice.WarehouseId,
                line.ProductId,
                cancellationToken);

            if (stock is null || line.Quantity > stock.Quantity)
            {
                throw new InsufficientStockException(
                    invoice.WarehouseId,
                    line.ProductId,
                    stock?.Quantity ?? 0,
                    line.Quantity);
            }

            stock.Decrease(line.Quantity);

            var transaction = InventoryTransaction.Create(
                invoice.WarehouseId,
                line.ProductId,
                InventoryTransactionType.Sale,
                line.Quantity,
                line.UnitPrice,
                "SalesInvoice",
                invoice.Id);

            await _transactions.AddAsync(transaction, cancellationToken);
        }

        await _receivables.AddAsync(
            Receivable.Create(
                invoice.CustomerId,
                total,
                invoice.InvoiceDate,
                invoice.Notes),
            cancellationToken);

        invoice.Confirm();
        _invoices.Update(invoice);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}