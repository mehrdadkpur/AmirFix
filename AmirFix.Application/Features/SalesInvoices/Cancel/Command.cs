using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.Cancel;

public sealed record CancelSalesInvoiceCommand(Guid Id) : IRequest;
