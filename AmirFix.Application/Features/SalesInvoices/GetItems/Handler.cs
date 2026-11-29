using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.GetItems;

public sealed class GetSalesInvoiceItemsHandler : IRequestHandler<GetSalesInvoiceItemsQuery, IReadOnlyList<SalesInvoiceItem>>
{
    private readonly ISalesInvoiceItemRepository _repository;
    public GetSalesInvoiceItemsHandler(ISalesInvoiceItemRepository repository) => _repository = repository;
    public async Task<IReadOnlyList<SalesInvoiceItem>> Handle(GetSalesInvoiceItemsQuery request, CancellationToken ct)
        => (await _repository.GetAllAsync(ct)).Where(x => x.SalesInvoiceId == request.SalesInvoiceId).ToList();
}