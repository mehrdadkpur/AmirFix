using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Expenses.GetById;

public sealed class GetExpenseByIdHandler : IRequestHandler<GetExpenseByIdQuery, Expense?> { private readonly IExpenseRepository _r; public GetExpenseByIdHandler(IExpenseRepository r) => _r = r; public Task<Expense?> Handle(GetExpenseByIdQuery x, CancellationToken ct) => _r.GetByIdAsync(x.Id, ct); }
