using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.Confirm;

public sealed record ConfirmSalesInvoiceCommand(Guid Id) : IRequest;
