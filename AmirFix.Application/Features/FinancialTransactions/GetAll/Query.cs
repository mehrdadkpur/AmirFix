using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.FinancialTransactions.GetAll;

public sealed record GetAllFinancialTransactionsQuery() : IRequest<IReadOnlyList<FinancialTransaction>>;
