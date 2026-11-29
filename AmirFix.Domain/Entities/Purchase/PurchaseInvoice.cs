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

    public static PurchaseInvoice Create(
        Guid supplierId,
        Guid warehouseId,
        string invoiceNumber,
        DateTime date,
        string? notes = null)
    {
        if (supplierId == Guid.Empty)
            throw new ArgumentException("Supplier ID is required.", nameof(supplierId));
        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse ID is required.", nameof(warehouseId));
        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new ArgumentException("Invoice number is required.", nameof(invoiceNumber));

        return new PurchaseInvoice
        {
            SupplierId = supplierId,
            WarehouseId = warehouseId,
            InvoiceNumber = invoiceNumber.Trim(),
            InvoiceDate = date,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            Status = PurchaseInvoiceStatus.Draft
        };
    }

    public void Confirm(decimal totalAmount)
    {
        if (Status != PurchaseInvoiceStatus.Draft)
            throw new InvalidOperationException("Only draft invoices can be confirmed.");
        if (totalAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(totalAmount));

        TotalAmount = totalAmount;
        Status = PurchaseInvoiceStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != PurchaseInvoiceStatus.Draft)
            throw new InvalidOperationException("Only draft invoices can be cancelled.");

        Status = PurchaseInvoiceStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }
}
