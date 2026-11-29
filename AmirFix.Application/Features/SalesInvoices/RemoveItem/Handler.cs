using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.RemoveItem;

public sealed class RemoveSalesInvoiceItemHandler : IRequestHandler<RemoveSalesInvoiceItemCommand> { private readonly ISalesInvoiceItemRepository _r; private readonly IUnitOfWork _u; public RemoveSalesInvoiceItemHandler(ISalesInvoiceItemRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(RemoveSalesInvoiceItemCommand x, CancellationToken ct) { var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Sales invoice item not found."); _r.Remove(e); await _u.SaveChangesAsync(ct); } }
