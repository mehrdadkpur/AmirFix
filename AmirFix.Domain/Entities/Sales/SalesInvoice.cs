namespace AmirFix.Domain.Entities.Sales;

public enum SalesInvoiceStatus { Draft = 1, Confirmed = 2, Cancelled = 3 }
public class SalesInvoice : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public string InvoiceNumber { get; private set; } = null!;
    public DateTime InvoiceDate { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public SalesInvoiceStatus Status { get; private set; }
    public string? Notes { get; private set; }
    private SalesInvoice() { }
    public static SalesInvoice Create(Guid customerId, Guid warehouseId, string invoiceNumber, DateTime date, string? notes = null)
        => new() { CustomerId = customerId, WarehouseId = warehouseId, InvoiceNumber = invoiceNumber, InvoiceDate = date, Notes = notes, Status = SalesInvoiceStatus.Draft };
    public void Confirm() { Status = SalesInvoiceStatus.Confirmed; UpdatedAt = DateTime.UtcNow; }
    public void Cancel() { Status = SalesInvoiceStatus.Cancelled; UpdatedAt = DateTime.UtcNow; }
}