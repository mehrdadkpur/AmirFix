using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.Payables.GetAll;

public sealed record GetAllPayablesQuery() : IRequest<IReadOnlyList<Payable>>;
