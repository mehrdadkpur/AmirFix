using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Payables.GetAll;

public sealed class GetAllPayablesHandler : IRequestHandler<GetAllPayablesQuery, IReadOnlyList<Payable>> { private readonly IPayableRepository _r; public GetAllPayablesHandler(IPayableRepository r) => _r = r; public Task<IReadOnlyList<Payable>> Handle(GetAllPayablesQuery x, CancellationToken ct) => _r.GetAllAsync(ct); }
