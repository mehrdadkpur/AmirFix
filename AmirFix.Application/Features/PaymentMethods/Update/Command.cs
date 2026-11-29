
using MediatR;
namespace AmirFix.Application.Features.PaymentMethods.Update;

public sealed record UpdatePaymentMethodCommand(Guid Id,
    string Name,
    string? Description) : IRequest;