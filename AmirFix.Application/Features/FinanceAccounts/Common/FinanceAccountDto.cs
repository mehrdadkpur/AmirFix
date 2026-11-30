using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.FinanceAccounts.Common;

public sealed record FinanceAccountDto(Guid Id, string Name, FinanceAccountType Type, string? BankName, string? AccountNumber, string? Iban, decimal OpeningBalance, decimal CurrentBalance, bool IsActive)
{
    public static FinanceAccountDto From(FinanceAccount x) => new(x.Id, x.Name, x.Type, x.BankName, x.AccountNumber, x.Iban, x.OpeningBalance, x.CurrentBalance, x.IsActive);
}
