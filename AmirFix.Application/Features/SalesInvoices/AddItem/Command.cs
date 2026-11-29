using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.AddItem;

public sealed record AddSalesInvoiceItemCommand(Guid SalesInvoiceId, Guid ProductId, decimal Quantity, decimal UnitPrice, decimal Discount) : IRequest<Guid>;
