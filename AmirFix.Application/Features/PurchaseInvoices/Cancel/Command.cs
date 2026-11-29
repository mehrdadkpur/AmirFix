using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.Cancel;

public sealed record CancelPurchaseInvoiceCommand(Guid Id) : IRequest;
