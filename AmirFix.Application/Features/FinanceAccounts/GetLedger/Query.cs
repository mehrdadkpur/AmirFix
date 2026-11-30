using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.GetLedger;
public sealed record FinanceAccountLedgerItemDto(Guid Id, DateTime TransactionDate, FinanceAccountTransactionType Type, decimal Amount, decimal Balance, Guid? ReferenceId, string? Description);
public sealed record FinanceAccountLedgerDto(Guid AccountId, string AccountName, decimal OpeningBalance, decimal CurrentBalance, IReadOnlyList<FinanceAccountLedgerItemDto> Transactions);
public sealed record GetFinanceAccountLedgerQuery(Guid AccountId, DateTime? FromDate, DateTime? ToDate) : IRequest<FinanceAccountLedgerDto>;
