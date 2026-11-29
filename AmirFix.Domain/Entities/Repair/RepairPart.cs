namespace AmirFix.Domain.Entities.Repair;

public class RepairPart : BaseEntity
{

    public Guid RepairOrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalAmount { get; private set; }
    private RepairPart() { }
    public static RepairPart Create(Guid order, Guid product, decimal quantity, decimal price) => new() { RepairOrderId = order, ProductId = product, Quantity = quantity, UnitPrice = price, TotalAmount = quantity * price };

}