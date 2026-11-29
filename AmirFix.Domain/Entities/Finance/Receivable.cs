namespace AmirFix.Domain.Entities.Finance;

public class Receivable : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public decimal Amount { get; private set; }
    public decimal PaidAmount { get; private set; }
    public DateTime DueDate { get; private set; }
    public string? Description { get; private set; }
    private Receivable() { }
    public static Receivable Create(Guid customer, decimal amount, DateTime due, string? description = null) => new() { CustomerId = customer, Amount = amount, DueDate = due, Description = description }; public void RegisterPayment(decimal amount) { PaidAmount += amount; UpdatedAt = DateTime.UtcNow; }
}