using MediatR;
using AmirFix.Domain.Entities.Purchase;
namespace AmirFix.Application.Features.PurchaseInvoices.GetAll;

public sealed record GetAllPurchaseInvoicesQuery() : IRequest<IReadOnlyList<PurchaseInvoice>>;
