using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Purchase;
using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.GetAll;

public sealed class GetAllPurchaseInvoicesHandler : IRequestHandler<GetAllPurchaseInvoicesQuery, IReadOnlyList<PurchaseInvoice>>
{
    private readonly IPurchaseInvoiceRepository _repository;
    public GetAllPurchaseInvoicesHandler(IPurchaseInvoiceRepository repository) => _repository = repository;
    public Task<IReadOnlyList<PurchaseInvoice>> Handle(GetAllPurchaseInvoicesQuery request, CancellationToken ct) => _repository.GetAllAsync(ct);
}