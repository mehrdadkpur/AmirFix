using AmirFix.Application.Features.FinanceAccounts.Common;
using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.Update;
public sealed record UpdateFinanceAccountCommand(Guid Id, string Name, string? BankName, string? AccountNumber, string? Iban) : IRequest<FinanceAccountDto>;
