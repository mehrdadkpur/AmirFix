using MediatR;
namespace AmirFix.Application.Features.Expenses.Create;

public sealed record CreateExpenseCommand(string Title, decimal Amount, DateTime ExpenseDate, string? Description, Guid? FinanceAccountId = null) : IRequest<Guid>;
