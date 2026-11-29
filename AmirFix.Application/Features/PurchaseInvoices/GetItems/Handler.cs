using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Purchase;
using MediatR;

namespace AmirFix.Application.Features.PurchaseInvoices.GetItems;

public sealed class GetPurchaseInvoiceItemsHandler
    : IRequestHandler<GetPurchaseInvoiceItemsQuery, IReadOnlyList<PurchaseInvoiceItem>>
{
    private readonly IPurchaseInvoiceItemRepository _repository;

    public GetPurchaseInvoiceItemsHandler(IPurchaseInvoiceItemRepository repository)
        => _repository = repository;

    public Task<IReadOnlyList<PurchaseInvoiceItem>> Handle(
        GetPurchaseInvoiceItemsQuery request,
        CancellationToken cancellationToken)
        => _repository.GetByInvoiceIdAsync(request.PurchaseInvoiceId, cancellationToken);
}
