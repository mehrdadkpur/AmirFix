namespace AmirFix.Domain.Entities.Finance;

public class Expense : BaseEntity
{
    public string Title { get; private set; } = null!; public decimal Amount { get; private set; }
    public DateTime ExpenseDate { get; private set; }
    public string? Description { get; private set; }
    public Guid? FinanceAccountId { get; private set; }
    private Expense() { }
    public static Expense Create(string title, decimal amount, DateTime date, string? description = null, Guid? financeAccountId = null) => new() { Title = title, Amount = amount, ExpenseDate = date, Description = description, FinanceAccountId = financeAccountId };
}
