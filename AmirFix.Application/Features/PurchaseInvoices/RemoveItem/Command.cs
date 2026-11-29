using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.RemoveItem;

public sealed record RemovePurchaseInvoiceItemCommand(Guid Id) : IRequest;
