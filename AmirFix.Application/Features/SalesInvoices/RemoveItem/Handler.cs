using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;

namespace AmirFix.Application.Features.SalesInvoices.RemoveItem;

public sealed class RemoveSalesInvoiceItemHandler : IRequestHandler<RemoveSalesInvoiceItemCommand>
{
    private readonly ISalesInvoiceItemRepository _items;
    private readonly ISalesInvoiceRepository _invoices;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveSalesInvoiceItemHandler(ISalesInvoiceItemRepository items, ISalesInvoiceRepository invoices, IUnitOfWork unitOfWork)
    {
        _items = items;
        _invoices = invoices;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RemoveSalesInvoiceItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _items.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Sales invoice item not found.");
        var invoice = await _invoices.GetByIdAsync(item.SalesInvoiceId, cancellationToken)
            ?? throw new KeyNotFoundException("Sales invoice not found.");
        if (invoice.Status != SalesInvoiceStatus.Draft)
            throw new InvalidOperationException("Only draft invoices can be edited.");

        _items.Remove(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}