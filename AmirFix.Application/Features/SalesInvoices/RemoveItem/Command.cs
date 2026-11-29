using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.RemoveItem;

public sealed record RemoveSalesInvoiceItemCommand(Guid Id) : IRequest;
