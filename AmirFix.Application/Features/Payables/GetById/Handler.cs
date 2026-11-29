using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Payables.GetById;

public sealed class GetPayableByIdHandler : IRequestHandler<GetPayableByIdQuery, Payable?> { private readonly IPayableRepository _r; public GetPayableByIdHandler(IPayableRepository r) => _r = r; public Task<Payable?> Handle(GetPayableByIdQuery x, CancellationToken ct) => _r.GetByIdAsync(x.Id, ct); }
