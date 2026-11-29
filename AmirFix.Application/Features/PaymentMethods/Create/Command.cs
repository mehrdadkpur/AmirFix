using MediatR;
namespace AmirFix.Application.Features.PaymentMethods.Create;

public sealed record CreatePaymentMethodCommand(
    string Name,
    string? Description) : IRequest<Guid>;