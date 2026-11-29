using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.Incomes.GetById;

public sealed record GetIncomeByIdQuery(Guid Id) : IRequest<Income?>;
