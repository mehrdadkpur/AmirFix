namespace AmirFix.Domain.Entities.Finance;

public class Receivable : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public decimal Amount { get; private set; }
    public decimal PaidAmount { get; private set; }
    public DateTime DueDate { get; private set; }
    public string? Description { get; private set; }

    private Receivable() { }

    public static Receivable Create(Guid customer, decimal amount, DateTime due, string? description = null)
    {
        if (customer == Guid.Empty) throw new ArgumentException("Customer is required.", nameof(customer));
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        return new Receivable { CustomerId = customer, Amount = amount, DueDate = due, Description = description };
    }

    public void RegisterPayment(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (PaidAmount + amount > Amount) throw new InvalidOperationException("Payment exceeds receivable balance.");
        PaidAmount += amount;
        UpdatedAt = DateTime.UtcNow;
    }
}