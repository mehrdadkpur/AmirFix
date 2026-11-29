using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.RemoveItem;

public sealed class RemovePurchaseInvoiceItemHandler : IRequestHandler<RemovePurchaseInvoiceItemCommand> { private readonly IPurchaseInvoiceItemRepository _r; private readonly IUnitOfWork _u; public RemovePurchaseInvoiceItemHandler(IPurchaseInvoiceItemRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(RemovePurchaseInvoiceItemCommand x, CancellationToken ct) { var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Purchase invoice item not found."); _r.Remove(e); await _u.SaveChangesAsync(ct); } }
