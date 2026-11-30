
namespace AmirFix.Domain.Entities.Finance;

public class Income : BaseEntity
{
    public string Title { get; private set; } = null!; public decimal Amount { get; private set; }
    public DateTime IncomeDate { get; private set; }
    public string? Description { get; private set; }
    public Guid? FinanceAccountId { get; private set; }
    private Income() { }
    public static Income Create(string title, decimal amount, DateTime date, string? description = null, Guid? financeAccountId = null) => new() { Title = title, Amount = amount, IncomeDate = date, Description = description, FinanceAccountId = financeAccountId };
}
