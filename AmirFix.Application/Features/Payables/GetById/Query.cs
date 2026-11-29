using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.Payables.GetById;

public sealed record GetPayableByIdQuery(Guid Id) : IRequest<Payable?>;
