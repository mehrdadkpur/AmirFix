using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.Receivables.GetAll;

public sealed record GetAllReceivablesQuery() : IRequest<IReadOnlyList<Receivable>>;
