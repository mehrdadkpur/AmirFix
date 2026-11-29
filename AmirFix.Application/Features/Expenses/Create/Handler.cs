using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Expenses.Create;

public sealed class CreateExpenseHandler : IRequestHandler<CreateExpenseCommand, Guid> { private readonly IExpenseRepository _expenses; private readonly IFinancialTransactionRepository _transactions; private readonly IUnitOfWork _u; public CreateExpenseHandler(IExpenseRepository expenses, IFinancialTransactionRepository transactions, IUnitOfWork u) { _expenses = expenses; _transactions = transactions; _u = u; } public async Task<Guid> Handle(CreateExpenseCommand x, CancellationToken ct) { if (x.Amount <= 0) throw new ArgumentOutOfRangeException(nameof(x.Amount)); var e = Expense.Create(x.Title, x.Amount, x.ExpenseDate, x.Description); await _expenses.AddAsync(e, ct); await _transactions.AddAsync(FinancialTransaction.Create(x.Amount, x.ExpenseDate, FinancialTransactionType.Expense, "Expense", e.Id, x.Description), ct); await _u.SaveChangesAsync(ct); return e.Id; } }
