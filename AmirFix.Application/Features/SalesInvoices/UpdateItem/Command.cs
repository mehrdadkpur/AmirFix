using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.UpdateItem;

public sealed record UpdateSalesInvoiceItemCommand(Guid Id, decimal Quantity, decimal UnitPrice, decimal Discount) : IRequest;
