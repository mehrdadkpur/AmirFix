using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Receivables.GetAll;

public sealed class GetAllReceivablesHandler : IRequestHandler<GetAllReceivablesQuery, IReadOnlyList<Receivable>> { private readonly IReceivableRepository _r; public GetAllReceivablesHandler(IReceivableRepository r) => _r = r; public Task<IReadOnlyList<Receivable>> Handle(GetAllReceivablesQuery x, CancellationToken ct) => _r.GetAllAsync(ct); }
