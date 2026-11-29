using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Incomes.GetAll;

public sealed class GetAllIncomesHandler : IRequestHandler<GetAllIncomesQuery, IReadOnlyList<Income>> { private readonly IIncomeRepository _r; public GetAllIncomesHandler(IIncomeRepository r) => _r = r; public Task<IReadOnlyList<Income>> Handle(GetAllIncomesQuery x, CancellationToken ct) => _r.GetAllAsync(ct); }
