using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Purchase;
using MediatR;

namespace AmirFix.Application.Features.PurchaseInvoices.UpdateItem;

public sealed class UpdatePurchaseInvoiceItemHandler
    : IRequestHandler<UpdatePurchaseInvoiceItemCommand>
{
    private readonly IPurchaseInvoiceRepository _invoices;
    private readonly IPurchaseInvoiceItemRepository _items;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePurchaseInvoiceItemHandler(
        IPurchaseInvoiceRepository invoices,
        IPurchaseInvoiceItemRepository items,
        IUnitOfWork unitOfWork)
    {
        _invoices = invoices;
        _items = items;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdatePurchaseInvoiceItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _items.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase invoice item not found.");

        var invoice = await _invoices.GetByIdAsync(item.PurchaseInvoiceId, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase invoice not found.");

        if (invoice.Status != PurchaseInvoiceStatus.Draft)
            throw new InvalidOperationException("Only items of draft invoices can be edited.");

        item.Update(request.Quantity, request.UnitPrice, request.Discount);
        _items.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
