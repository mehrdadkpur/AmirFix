using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Purchase;
using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.Create;

public sealed class CreatePurchaseInvoiceHandler : IRequestHandler<CreatePurchaseInvoiceCommand, Guid> { private readonly IPurchaseInvoiceRepository _r; private readonly IUnitOfWork _u; public CreatePurchaseInvoiceHandler(IPurchaseInvoiceRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task<Guid> Handle(CreatePurchaseInvoiceCommand x, CancellationToken ct) { var e = PurchaseInvoice.Create(x.SupplierId, x.WarehouseId, x.InvoiceNumber, x.InvoiceDate, x.Notes); await _r.AddAsync(e, ct); await _u.SaveChangesAsync(ct); return e.Id; } }
