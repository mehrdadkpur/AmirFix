using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.Payments.GetAll;

public sealed record GetAllPaymentsQuery() : IRequest<IReadOnlyList<Payment>>;
