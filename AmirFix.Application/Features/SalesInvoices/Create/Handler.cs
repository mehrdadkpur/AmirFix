using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.Create;

public sealed class CreateSalesInvoiceHandler : IRequestHandler<CreateSalesInvoiceCommand, Guid> { private readonly ISalesInvoiceRepository _r; private readonly IUnitOfWork _u; public CreateSalesInvoiceHandler(ISalesInvoiceRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task<Guid> Handle(CreateSalesInvoiceCommand x, CancellationToken ct) { var e = SalesInvoice.Create(x.CustomerId, x.WarehouseId, x.InvoiceNumber, x.InvoiceDate, x.Notes); await _r.AddAsync(e, ct); await _u.SaveChangesAsync(ct); return e.Id; } }
