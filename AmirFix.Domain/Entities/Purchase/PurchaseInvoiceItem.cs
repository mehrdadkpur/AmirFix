
namespace AmirFix.Domain.Entities.Purchase;

public class PurchaseInvoiceItem : BaseEntity
{
    public Guid PurchaseInvoiceId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TotalAmount { get; private set; }

    private PurchaseInvoiceItem() { }

    public static PurchaseInvoiceItem Create(
        Guid invoice,
        Guid product,
        decimal quantity,
        decimal unitPrice,
        decimal discount = 0)
    {
        Validate(invoice, product, quantity, unitPrice, discount);

        var item = new PurchaseInvoiceItem
        {
            PurchaseInvoiceId = invoice,
            ProductId = product,
            Quantity = quantity,
            UnitPrice = unitPrice,
            DiscountAmount = discount,
            TotalAmount = (quantity * unitPrice) - discount
        };
        item.MarkAsCreated();
        return item;
    }

    public void Update(decimal quantity, decimal unitPrice, decimal discount)
    {
        Validate(PurchaseInvoiceId, ProductId, quantity, unitPrice, discount);

        Quantity = quantity;
        UnitPrice = unitPrice;
        DiscountAmount = discount;
        TotalAmount = (quantity * unitPrice) - discount;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void Validate(
        Guid invoice,
        Guid product,
        decimal quantity,
        decimal unitPrice,
        decimal discount)
    {
        if (invoice == Guid.Empty)
            throw new ArgumentException("Purchase invoice ID is required.", nameof(invoice));
        if (product == Guid.Empty)
            throw new ArgumentException("Product ID is required.", nameof(product));
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");
        if (discount < 0 || discount > quantity * unitPrice)
            throw new ArgumentOutOfRangeException(nameof(discount), "Discount must be between zero and the line gross amount.");
    }
}
