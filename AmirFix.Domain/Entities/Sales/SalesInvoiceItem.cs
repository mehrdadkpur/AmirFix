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
    {
        Validate(invoice, product, quantity, unitPrice, discount);
        var item = new SalesInvoiceItem
        {
            SalesInvoiceId = invoice,
            ProductId = product,
            Quantity = quantity,
            UnitPrice = unitPrice,
            DiscountAmount = discount,
            TotalAmount = quantity * unitPrice - discount
        };
        item.MarkAsCreated();
        return item;
    }

    public void Update(decimal quantity, decimal unitPrice, decimal discount)
    {
        Validate(SalesInvoiceId, ProductId, quantity, unitPrice, discount);
        Quantity = quantity;
        UnitPrice = unitPrice;
        DiscountAmount = discount;
        TotalAmount = quantity * unitPrice - discount;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void Validate(Guid invoice, Guid product, decimal quantity, decimal unitPrice, decimal discount)
    {
        if (invoice == Guid.Empty) throw new ArgumentException("Sales invoice is required.", nameof(invoice));
        if (product == Guid.Empty) throw new ArgumentException("Product is required.", nameof(product));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
        if (discount < 0 || discount > quantity * unitPrice)
            throw new ArgumentOutOfRangeException(nameof(discount), "Discount must be between zero and the gross line amount.");
    }
}