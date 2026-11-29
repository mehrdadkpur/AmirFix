using MediatR;
namespace AmirFix.Application.Features.PaymentMethods.Deactivate;

public sealed record DeactivatePaymentMethodCommand(Guid Id) : IRequest;