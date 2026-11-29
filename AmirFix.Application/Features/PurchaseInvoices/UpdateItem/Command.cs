using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.UpdateItem;

public sealed record UpdatePurchaseInvoiceItemCommand(Guid Id, decimal Quantity, decimal UnitPrice, decimal Discount) : IRequest;
