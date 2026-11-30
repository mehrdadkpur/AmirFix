using AmirFix.Application.Features.FinanceAccounts.Common;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.Create;

public sealed record CreateFinanceAccountCommand(string Name, FinanceAccountType Type, decimal OpeningBalance, string? BankName, string? AccountNumber, string? Iban) : IRequest<FinanceAccountDto>;
