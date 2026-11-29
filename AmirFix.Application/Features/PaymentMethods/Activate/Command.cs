
using MediatR;
namespace AmirFix.Application.Features.PaymentMethods.Activate;

public sealed record ActivatePaymentMethodCommand(Guid Id) : IRequest;