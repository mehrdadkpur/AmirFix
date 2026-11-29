namespace AmirFix.Domain.Entities.Finance;

public class Payable : BaseEntity
{
    public Guid SupplierId { get; private set; }
    public decimal Amount { get; private set; }
    public decimal PaidAmount { get; private set; }
    public DateTime DueDate { get; private set; }
    public string? Description { get; private set; }
    private Payable() { }
    public static Payable Create(Guid supplier, decimal amount, DateTime due, string? description = null) => new() { SupplierId = supplier, Amount = amount, DueDate = due, Description = description }; public void RegisterPayment(decimal amount) { PaidAmount += amount; UpdatedAt = DateTime.UtcNow; }
}
