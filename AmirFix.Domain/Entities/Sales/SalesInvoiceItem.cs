namespace AmirFix.Domain.Entities.Sales;

public class SalesInvoiceItem : BaseEntity
{
    public Guid SalesInvoiceId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    private SalesInvoiceItem() { }
    public static SalesInvoiceItem Create(Guid invoice, Guid product, decimal quantity, decimal unitPrice, decimal discount = 0)
        => new() { SalesInvoiceId = invoice, ProductId = product, Quantity = quantity, UnitPrice = unitPrice, DiscountAmount = discount, TotalAmount = quantity * unitPrice - discount };
    public void Update(decimal quantity, decimal unitPrice, decimal discount) { Quantity = quantity; UnitPrice = unitPrice; DiscountAmount = discount; TotalAmount = quantity * unitPrice - discount; UpdatedAt = DateTime.UtcNow; }
}