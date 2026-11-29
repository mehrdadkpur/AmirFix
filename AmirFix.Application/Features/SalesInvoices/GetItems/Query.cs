using MediatR;
using AmirFix.Domain.Entities.Sales;
namespace AmirFix.Application.Features.SalesInvoices.GetItems;

public sealed record GetSalesInvoiceItemsQuery(Guid SalesInvoiceId) : IRequest<IReadOnlyList<SalesInvoiceItem>>;
