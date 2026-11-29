using MediatR;
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.FinancialTransactions.GetById;

public sealed record GetFinancialTransactionByIdQuery(Guid Id) : IRequest<FinancialTransaction?>;
