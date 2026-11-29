using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.Receivables.GetById;

public sealed record GetReceivableByIdQuery(Guid Id) : IRequest<Receivable?>;
