using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Expenses.GetAll;

public sealed class GetAllExpensesHandler : IRequestHandler<GetAllExpensesQuery, IReadOnlyList<Expense>> { private readonly IExpenseRepository _r; public GetAllExpensesHandler(IExpenseRepository r) => _r = r; public Task<IReadOnlyList<Expense>> Handle(GetAllExpensesQuery x, CancellationToken ct) => _r.GetAllAsync(ct); }
