using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.Expenses.GetAll;

public sealed record GetAllExpensesQuery() : IRequest<IReadOnlyList<Expense>>;
