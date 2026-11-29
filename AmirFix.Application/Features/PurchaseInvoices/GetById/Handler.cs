using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Purchase;
using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.GetById;

public sealed class GetPurchaseInvoiceByIdHandler : IRequestHandler<GetPurchaseInvoiceByIdQuery, PurchaseInvoice?>
{
    private readonly IPurchaseInvoiceRepository _repository;
    public GetPurchaseInvoiceByIdHandler(IPurchaseInvoiceRepository repository) => _repository = repository;
    public Task<PurchaseInvoice?> Handle(GetPurchaseInvoiceByIdQuery request, CancellationToken ct) => _repository.GetByIdAsync(request.Id, ct);
}