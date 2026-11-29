using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.UpdateItem;

public sealed class UpdatePurchaseInvoiceItemHandler : IRequestHandler<UpdatePurchaseInvoiceItemCommand> { private readonly IPurchaseInvoiceItemRepository _r; private readonly IUnitOfWork _u; public UpdatePurchaseInvoiceItemHandler(IPurchaseInvoiceItemRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(UpdatePurchaseInvoiceItemCommand x, CancellationToken ct) { if (x.Quantity <= 0 || x.UnitPrice < 0 || x.Discount < 0) throw new ArgumentOutOfRangeException(); var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Purchase invoice item not found."); e.Update(x.Quantity, x.UnitPrice, x.Discount); _r.Update(e); await _u.SaveChangesAsync(ct); } }
