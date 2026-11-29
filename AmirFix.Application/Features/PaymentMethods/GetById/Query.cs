using MediatR;
using AmirFix.Application.Features.PaymentMethods.Common;
namespace AmirFix.Application.Features.PaymentMethods.GetById;

public sealed record GetPaymentMethodByIdQuery(Guid Id) : IRequest<PaymentMethodDto?>;