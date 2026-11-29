using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.GetById;

public sealed class GetSalesInvoiceByIdHandler : IRequestHandler<GetSalesInvoiceByIdQuery, SalesInvoice?>
{
    private readonly ISalesInvoiceRepository _repository;
    public GetSalesInvoiceByIdHandler(ISalesInvoiceRepository repository) => _repository = repository;
    public Task<SalesInvoice?> Handle(GetSalesInvoiceByIdQuery request, CancellationToken ct) => _repository.GetByIdAsync(request.Id, ct);
}
