
public enum RepairOrderStatus { Registered = 1, Diagnosing = 2, WaitingForApproval = 3, Approved = 4, InRepair = 5, Ready = 6, Delivered = 7, Cancelled = 8 }
public class RepairOrder : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public string OrderNumber { get; private set; } = null!;
    public DateTime ReceivedAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public RepairOrderStatus Status { get; private set; }
    public decimal LaborAmount { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string? Notes { get; private set; }
    private RepairOrder() { }
    public static RepairOrder Create(Guid customerId, string orderNumber, DateTime receivedAt, string? notes = null)
        => new() { CustomerId = customerId, OrderNumber = orderNumber, ReceivedAt = receivedAt, Notes = notes, Status = RepairOrderStatus.Registered };
    public void SetStatus(RepairOrderStatus status) { Status = status; if (status == RepairOrderStatus.Delivered) DeliveredAt = DateTime.UtcNow; UpdatedAt = DateTime.UtcNow; }
}