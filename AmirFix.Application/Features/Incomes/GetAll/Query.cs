using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.Incomes.GetAll;

public sealed record GetAllIncomesQuery() : IRequest<IReadOnlyList<Income>>;
