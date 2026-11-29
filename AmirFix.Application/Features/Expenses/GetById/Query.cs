using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.Expenses.GetById;

public sealed record GetExpenseByIdQuery(Guid Id) : IRequest<Expense?>;
