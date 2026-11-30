namespace AmirFix.Domain.Entities.Finance;

public enum FinanceAccountType { Cash = 1, Bank = 2 }

public sealed class FinanceAccount : BaseEntity
{
    public string Name { get; private set; } = null!;
    public FinanceAccountType Type { get; private set; }
    public string? BankName { get; private set; }
    public string? AccountNumber { get; private set; }
    public string? Iban { get; private set; }
    public decimal OpeningBalance { get; private set; }
    public decimal CurrentBalance { get; private set; }
    public bool IsActive { get; private set; }

    private FinanceAccount() { }

    public static FinanceAccount Create(string name, FinanceAccountType type, decimal openingBalance,
        string? bankName = null, string? accountNumber = null, string? iban = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("نام حساب الزامی است.");
        if (!Enum.IsDefined(type)) throw new ArgumentOutOfRangeException(nameof(type));
        if (type == FinanceAccountType.Cash && (!string.IsNullOrWhiteSpace(bankName) ||
            !string.IsNullOrWhiteSpace(accountNumber) || !string.IsNullOrWhiteSpace(iban)))
            throw new ArgumentException("اطلاعات بانکی فقط برای حساب بانکی قابل ثبت است.");
        return new FinanceAccount
        {
            Name = name.Trim(), Type = type, OpeningBalance = openingBalance, CurrentBalance = openingBalance,
            BankName = bankName?.Trim(), AccountNumber = accountNumber?.Trim(), Iban = iban?.Trim(), IsActive = true
        };
    }

    public void Update(string name, FinanceAccountType type, string? bankName, string? accountNumber, string? iban)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("نام حساب الزامی است.");
        if (!Enum.IsDefined(type)) throw new ArgumentOutOfRangeException(nameof(type));
        if (type == FinanceAccountType.Cash && (!string.IsNullOrWhiteSpace(bankName) || !string.IsNullOrWhiteSpace(accountNumber) || !string.IsNullOrWhiteSpace(iban)))
            throw new ArgumentException("اطلاعات بانکی فقط برای حساب بانکی قابل ثبت است.");
        Name = name.Trim(); Type = type; BankName = bankName?.Trim(); AccountNumber = accountNumber?.Trim();
        Iban = iban?.Trim(); MarkAsUpdated();
    }

    public void Deactivate() { IsActive = false; MarkAsUpdated(); }
    public void Activate() { IsActive = true; MarkAsUpdated(); }

    public void RegisterInflow(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        CurrentBalance += amount; MarkAsUpdated();
    }

    public void RegisterOutflow(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (CurrentBalance < amount) throw new InvalidOperationException("موجودی حساب کافی نیست.");
        CurrentBalance -= amount; MarkAsUpdated();
    }
}
