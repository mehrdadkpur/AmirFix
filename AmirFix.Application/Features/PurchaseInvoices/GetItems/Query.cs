using AmirFix.Domain.Entities.Purchase;
using MediatR;

namespace AmirFix.Application.Features.PurchaseInvoices.GetItems;

public sealed record GetPurchaseInvoiceItemsQuery(Guid PurchaseInvoiceId) : IRequest<IReadOnlyList<PurchaseInvoiceItem>>;
