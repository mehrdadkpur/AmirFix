using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.Cancel;

public sealed class CancelSalesInvoiceHandler : IRequestHandler<CancelSalesInvoiceCommand> { private readonly ISalesInvoiceRepository _r; private readonly IUnitOfWork _u; public CancelSalesInvoiceHandler(ISalesInvoiceRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(CancelSalesInvoiceCommand x, CancellationToken ct) { var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Sales invoice not found."); if (e.Status == SalesInvoiceStatus.Confirmed) throw new InvalidOperationException("Confirmed invoice cannot be cancelled by this use case."); e.Cancel(); _r.Update(e); await _u.SaveChangesAsync(ct); } }
