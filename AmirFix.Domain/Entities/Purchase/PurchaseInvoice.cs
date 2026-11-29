namespace AmirFix.Domain.Entities.Purchase;

public enum PurchaseInvoiceStatus { Draft = 1, Confirmed = 2, Cancelled = 3 }
public class PurchaseInvoice : BaseEntity
{
    public Guid SupplierId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public string InvoiceNumber { get; private set; } = null!;
    public DateTime InvoiceDate { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public PurchaseInvoiceStatus Status { get; private set; }
    public string? Notes { get; private set; }
    private PurchaseInvoice() { }
    public static PurchaseInvoice Create(Guid supplierId, Guid warehouseId, string invoiceNumber, DateTime date, string? notes = null)
        => new() { SupplierId = supplierId, WarehouseId = warehouseId, InvoiceNumber = invoiceNumber, InvoiceDate = date, Notes = notes, Status = PurchaseInvoiceStatus.Draft };
    public void Confirm() { Status = PurchaseInvoiceStatus.Confirmed; UpdatedAt = DateTime.UtcNow; }
    public void Cancel() { Status = PurchaseInvoiceStatus.Cancelled; UpdatedAt = DateTime.UtcNow; }
}