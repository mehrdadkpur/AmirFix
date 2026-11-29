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
    {
        if (customerId == Guid.Empty) throw new ArgumentException("Customer is required.", nameof(customerId));
        if (warehouseId == Guid.Empty) throw new ArgumentException("Warehouse is required.", nameof(warehouseId));
        if (string.IsNullOrWhiteSpace(invoiceNumber)) throw new ArgumentException("Invoice number is required.", nameof(invoiceNumber));

        var invoice = new SalesInvoice
        {
            CustomerId = customerId,
            WarehouseId = warehouseId,
            InvoiceNumber = invoiceNumber.Trim(),
            InvoiceDate = date,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            Status = SalesInvoiceStatus.Draft
        };
        invoice.MarkAsCreated();
        return invoice;
    }

    public void Confirm(decimal totalAmount)
    {
        if (Status != SalesInvoiceStatus.Draft) throw new InvalidOperationException("Only draft invoices can be confirmed.");
        if (totalAmount < 0) throw new ArgumentOutOfRangeException(nameof(totalAmount));
        TotalAmount = totalAmount;
        Status = SalesInvoiceStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != SalesInvoiceStatus.Draft) throw new InvalidOperationException("Only draft invoices can be cancelled.");
        Status = SalesInvoiceStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }
}