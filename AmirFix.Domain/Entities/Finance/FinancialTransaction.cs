namespace AmirFix.Domain.Entities.Finance;

public enum FinancialTransactionType { Income = 1, Expense = 2, CustomerPayment = 3, SupplierPayment = 4 }
public class FinancialTransaction : BaseEntity
{
    public decimal Amount { get; private set; }
    public DateTime TransactionDate { get; private set; }
    public FinancialTransactionType Type { get; private set; }
    public string? ReferenceType { get; private set; }
    public Guid? ReferenceId { get; private set; }
    public string? Description { get; private set; }
    private FinancialTransaction() { }
    public static FinancialTransaction Create(decimal amount, DateTime date, FinancialTransactionType type, string? referenceType = null, Guid? referenceId = null, string? description = null)
        => new() { Amount = amount, TransactionDate = date, Type = type, ReferenceType = referenceType, ReferenceId = referenceId, Description = description };
}