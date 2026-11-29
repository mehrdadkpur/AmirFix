using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.Payments.GetById;

public sealed record GetPaymentByIdQuery(Guid Id) : IRequest<Payment?>;
