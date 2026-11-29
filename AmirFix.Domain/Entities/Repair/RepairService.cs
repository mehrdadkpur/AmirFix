namespace AmirFix.Domain.Entities.Repair;

public class RepairService : BaseEntity
{

    public Guid RepairOrderId { get; private set; }
    public Guid ServiceId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalAmount { get; private set; }
    private RepairService() { }
    public static RepairService Create(Guid order, Guid service, decimal quantity, decimal price) => new() { RepairOrderId = order, ServiceId = service, Quantity = quantity, UnitPrice = price, TotalAmount = quantity * price };

}