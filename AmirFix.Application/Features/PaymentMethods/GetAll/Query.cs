
using MediatR;
using AmirFix.Application.Features.PaymentMethods.Common;
namespace AmirFix.Application.Features.PaymentMethods.GetAll;

public sealed record GetAllPaymentMethodsQuery() : IRequest<IReadOnlyList<PaymentMethodDto>>;