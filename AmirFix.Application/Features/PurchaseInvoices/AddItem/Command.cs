using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.AddItem;

public sealed record AddPurchaseInvoiceItemCommand(Guid PurchaseInvoiceId, Guid ProductId, decimal Quantity, decimal UnitPrice, decimal Discount) : IRequest<Guid>;
