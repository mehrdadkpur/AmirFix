using MediatR;
using AmirFix.Domain.Entities.Purchase;
namespace AmirFix.Application.Features.PurchaseInvoices.GetById;

public sealed record GetPurchaseInvoiceByIdQuery(Guid Id) : IRequest<PurchaseInvoice?>;
