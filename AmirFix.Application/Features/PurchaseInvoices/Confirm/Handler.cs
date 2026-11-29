using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Inventory;
using AmirFix.Domain.Entities.Purchase;
using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.Confirm;

public sealed class ConfirmPurchaseInvoiceHandler : IRequestHandler<ConfirmPurchaseInvoiceCommand> 
{ 
    private readonly IPurchaseInvoiceRepository _invoices; 
    private readonly IPurchaseInvoiceItemRepository _items; 
    private readonly IStockRepository _stocks; 
    private readonly IInventoryTransactionRepository _transactions; 
    private readonly IPayableRepository _payables; 
    private readonly IUnitOfWork _u; 
    public ConfirmPurchaseInvoiceHandler(
        IPurchaseInvoiceRepository invoices, 
        IPurchaseInvoiceItemRepository items, 
        IStockRepository stocks, 
        IInventoryTransactionRepository transactions, 
        IPayableRepository payables, IUnitOfWork u) 
    { 
        _invoices = invoices; 
        _items = items; 
        _stocks = stocks; 
        _transactions = transactions;
        _payables = payables; _u = u;
    } 
    public async Task Handle(ConfirmPurchaseInvoiceCommand x, CancellationToken ct) 
    { 
        var invoice = await _invoices.GetByIdAsync(x.Id, ct) ?? 
            throw new KeyNotFoundException("Purchase invoice not found."); 
        if (invoice.Status != PurchaseInvoiceStatus.Draft) 
            throw new InvalidOperationException("Only draft invoices can be confirmed."); 
        var lines = (await _items.GetAllAsync(ct)).Where(i => i.PurchaseInvoiceId == invoice.Id).ToList(); 
        if (lines.Count == 0) throw new InvalidOperationException("Invoice has no items."); 
        var total = lines.Sum(i => i.TotalAmount); foreach (var line in lines) 
        { 
            var stock = (await _stocks.GetAllAsync(ct)).FirstOrDefault(s => s.WarehouseId == invoice.WarehouseId && s.ProductId == line.ProductId); if (stock is null) { stock = Stock.Create(invoice.WarehouseId, line.ProductId); await _stocks.AddAsync(stock, ct); } stock.Increase(line.Quantity); await _transactions.AddAsync(InventoryTransaction.Create(invoice.WarehouseId, line.ProductId, InventoryTransactionType.Purchase, line.Quantity, line.UnitPrice, "PurchaseInvoice", invoice.Id), ct); } await _payables.AddAsync(Payable.Create(invoice.SupplierId, total, invoice.InvoiceDate, invoice.Notes), ct); invoice.Confirm(); _invoices.Update(invoice); await _u.SaveChangesAsync(ct); } }
