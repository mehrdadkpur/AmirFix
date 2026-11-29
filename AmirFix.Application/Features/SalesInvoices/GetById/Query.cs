using MediatR;
using AmirFix.Domain.Entities.Sales;
namespace AmirFix.Application.Features.SalesInvoices.GetById;

public sealed record GetSalesInvoiceByIdQuery(Guid Id) : IRequest<SalesInvoice?>;
