using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.GetAll;

public sealed class GetAllSalesInvoicesHandler : IRequestHandler<GetAllSalesInvoicesQuery, IReadOnlyList<SalesInvoice>>
{
    private readonly ISalesInvoiceRepository _repository;
    public GetAllSalesInvoicesHandler(ISalesInvoiceRepository repository) => _repository = repository;
    public Task<IReadOnlyList<SalesInvoice>> Handle(GetAllSalesInvoicesQuery request, CancellationToken ct) => _repository.GetAllAsync(ct);
}