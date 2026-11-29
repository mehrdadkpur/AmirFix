using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Receivables.GetById;

public sealed class GetReceivableByIdHandler : IRequestHandler<GetReceivableByIdQuery, Receivable?> { private readonly IReceivableRepository _r; public GetReceivableByIdHandler(IReceivableRepository r) => _r = r; public Task<Receivable?> Handle(GetReceivableByIdQuery x, CancellationToken ct) => _r.GetByIdAsync(x.Id, ct); }
