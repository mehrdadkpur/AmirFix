using MediatR;
using AmirFix.Domain.Entities.Sales;
namespace AmirFix.Application.Features.SalesInvoices.GetAll;

public sealed record GetAllSalesInvoicesQuery() : IRequest<IReadOnlyList<SalesInvoice>>;
