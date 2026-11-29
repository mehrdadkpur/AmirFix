using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;

namespace AmirFix.Application.Features.SalesInvoices.UpdateItem;

public sealed class UpdateSalesInvoiceItemHandler : IRequestHandler<UpdateSalesInvoiceItemCommand>
{
    private readonly ISalesInvoiceItemRepository _items;
    private readonly ISalesInvoiceRepository _invoices;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSalesInvoiceItemHandler(ISalesInvoiceItemRepository items, ISalesInvoiceRepository invoices, IUnitOfWork unitOfWork)
    {
        _items = items;
        _invoices = invoices;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateSalesInvoiceItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _items.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Sales invoice item not found.");
        var invoice = await _invoices.GetByIdAsync(item.SalesInvoiceId, cancellationToken)
            ?? throw new KeyNotFoundException("Sales invoice not found.");
        if (invoice.Status != SalesInvoiceStatus.Draft)
            throw new InvalidOperationException("Only draft invoices can be edited.");

        item.Update(request.Quantity, request.UnitPrice, request.Discount);
        _items.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}