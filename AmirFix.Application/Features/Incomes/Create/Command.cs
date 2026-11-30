using MediatR;
namespace AmirFix.Application.Features.Incomes.Create;

public sealed record CreateIncomeCommand(string Title, decimal Amount, DateTime IncomeDate, string? Description, Guid? FinanceAccountId = null) : IRequest<Guid>;
