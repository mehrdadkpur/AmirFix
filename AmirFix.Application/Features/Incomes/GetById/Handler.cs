using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Incomes.GetById;

public sealed class GetIncomeByIdHandler : IRequestHandler<GetIncomeByIdQuery, Income?> { private readonly IIncomeRepository _r; public GetIncomeByIdHandler(IIncomeRepository r) => _r = r; public Task<Income?> Handle(GetIncomeByIdQuery x, CancellationToken ct) => _r.GetByIdAsync(x.Id, ct); }
