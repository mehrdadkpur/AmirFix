namespace AmirFix.Domain.Entities.Finance;

public enum FinanceAccountTransactionType { OpeningBalance = 1, CustomerReceipt = 2, SupplierPayment = 3, Income = 4, Expense = 5, TransferIn = 6, TransferOut = 7 }

public sealed class FinanceAccountTransaction : BaseEntity
{
    public Guid FinanceAccountId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime TransactionDate { get; private set; }
    public FinanceAccountTransactionType Type { get; private set; }
    public Guid? ReferenceId { get; private set; }
    public string? Description { get; private set; }

    private FinanceAccountTransaction() { }

    public static FinanceAccountTransaction Create(Guid accountId, decimal amount, DateTime date,
        FinanceAccountTransactionType type, Guid? referenceId = null, string? description = null)
    {
        if (accountId == Guid.Empty) throw new ArgumentException("حساب مالی نامعتبر است.");
        if (amount == 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (!Enum.IsDefined(type)) throw new ArgumentOutOfRangeException(nameof(type));
        return new FinanceAccountTransaction { FinanceAccountId = accountId, Amount = amount,
            TransactionDate = date, Type = type, ReferenceId = referenceId, Description = description?.Trim() };
    }
}
