using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.Confirm;

public sealed record ConfirmPurchaseInvoiceCommand(Guid Id) : IRequest;
