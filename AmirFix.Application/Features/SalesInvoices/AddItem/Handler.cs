using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.AddItem;

public sealed class AddSalesInvoiceItemHandler : IRequestHandler<AddSalesInvoiceItemCommand, Guid> { private readonly ISalesInvoiceRepository _invoices; private readonly ISalesInvoiceItemRepository _items; private readonly IUnitOfWork _u; public AddSalesInvoiceItemHandler(ISalesInvoiceRepository invoices, ISalesInvoiceItemRepository items, IUnitOfWork u) { _invoices = invoices; _items = items; _u = u; } public async Task<Guid> Handle(AddSalesInvoiceItemCommand x, CancellationToken ct) { var invoice = await _invoices.GetByIdAsync(x.SalesInvoiceId, ct) ?? throw new KeyNotFoundException("Sales invoice not found."); if (invoice.Status != SalesInvoiceStatus.Draft) throw new InvalidOperationException("Only draft invoices can be edited."); if (x.Quantity <= 0 || x.UnitPrice < 0 || x.Discount < 0) throw new ArgumentOutOfRangeException(); var e = SalesInvoiceItem.Create(x.SalesInvoiceId, x.ProductId, x.Quantity, x.UnitPrice, x.Discount); await _items.AddAsync(e, ct); await _u.SaveChangesAsync(ct); return e.Id; } }
