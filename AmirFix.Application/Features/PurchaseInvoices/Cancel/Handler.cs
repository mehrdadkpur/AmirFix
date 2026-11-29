using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Purchase;
using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.Cancel;

public sealed class CancelPurchaseInvoiceHandler : IRequestHandler<CancelPurchaseInvoiceCommand> { private readonly IPurchaseInvoiceRepository _r; private readonly IUnitOfWork _u; public CancelPurchaseInvoiceHandler(IPurchaseInvoiceRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(CancelPurchaseInvoiceCommand x, CancellationToken ct) { var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Purchase invoice not found."); if (e.Status == PurchaseInvoiceStatus.Confirmed) throw new InvalidOperationException("Confirmed invoice cannot be cancelled by this use case."); e.Cancel(); _r.Update(e); await _u.SaveChangesAsync(ct); } }
