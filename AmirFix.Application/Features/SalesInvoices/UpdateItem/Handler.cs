using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.UpdateItem;

public sealed class UpdateSalesInvoiceItemHandler : IRequestHandler<UpdateSalesInvoiceItemCommand> { private readonly ISalesInvoiceItemRepository _r; private readonly IUnitOfWork _u; public UpdateSalesInvoiceItemHandler(ISalesInvoiceItemRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(UpdateSalesInvoiceItemCommand x, CancellationToken ct) { if (x.Quantity <= 0 || x.UnitPrice < 0 || x.Discount < 0) throw new ArgumentOutOfRangeException(); var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Sales invoice item not found."); e.Update(x.Quantity, x.UnitPrice, x.Discount); _r.Update(e); await _u.SaveChangesAsync(ct); } }
