
using AmirFix.Domain.Entities.Inventory;

namespace AmirFix.Domain.Entities.Catalog;

public class Product : BaseEntity
{
    public Guid ProductCategoryId { get; private set; }

    public Guid? ProductBrandId { get; private set; }

    public Guid ProductUnitId { get; private set; }

    public string Name { get; private set; } = null!;

    public string Code { get; private set; } = null!;

    public string? Barcode { get; private set; }

    public decimal PurchasePrice { get; private set; }

    public decimal SalePrice { get; private set; }

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public ProductCategory ProductCategory { get; private set; } = null!;

    public ProductBrand? ProductBrand { get; private set; }

    public ProductUnit ProductUnit { get; private set; } = null!;

    public ICollection<Stock> Stocks { get; private set; }


    private Product()
    {
    }

    private Product(
        Guid productCategoryId,
        Guid? productBrandId,
        Guid productUnitId,
        string name,
        string code,
        string? barcode,
        decimal purchasePrice,
        decimal salePrice,
        string? description)
    {
        ProductCategoryId = productCategoryId;
        ProductBrandId = productBrandId;
        ProductUnitId = productUnitId;
        Name = name;
        Code = code;
        Barcode = barcode;
        PurchasePrice = purchasePrice;
        SalePrice = salePrice;
        Description = description;
        IsActive = true;
    }

    public static Product Create(
        Guid productCategoryId,
        Guid? productBrandId,
        Guid productUnitId,
        string name,
        string code,
        string? barcode,
        decimal purchasePrice,
        decimal salePrice,
        string? description)
    {
        ValidateReferences(
            productCategoryId,
            productBrandId,
            productUnitId);

        ValidateDetails(
            name,
            code,
            purchasePrice,
            salePrice);

        var product = new Product(
            productCategoryId,
            productBrandId,
            productUnitId,
            name.Trim(),
            code.Trim(),
            NormalizeOptionalValue(barcode),
            purchasePrice,
            salePrice,
            NormalizeOptionalValue(description));

        product.MarkAsCreated();

        return product;
    }

    public void Update(
        Guid productCategoryId,
        Guid? productBrandId,
        Guid productUnitId,
        string name,
        string code,
        string? barcode,
        decimal purchasePrice,
        decimal salePrice,
        string? description)
    {
        ValidateReferences(
            productCategoryId,
            productBrandId,
            productUnitId);

        ValidateDetails(
            name,
            code,
            purchasePrice,
            salePrice);

        ProductCategoryId = productCategoryId;
        ProductBrandId = productBrandId;
        ProductUnitId = productUnitId;
        Name = name.Trim();
        Code = code.Trim();
        Barcode = NormalizeOptionalValue(barcode);
        PurchasePrice = purchasePrice;
        SalePrice = salePrice;
        Description = NormalizeOptionalValue(description);

        MarkAsUpdated();
    }

    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        MarkAsUpdated();
    }

    private static void ValidateReferences(
        Guid productCategoryId,
        Guid? productBrandId,
        Guid productUnitId)
    {
        if (productCategoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product category is required.",
                nameof(productCategoryId));
        }

        if (productBrandId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product brand cannot be an empty identifier.",
                nameof(productBrandId));
        }

        if (productUnitId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product unit is required.",
                nameof(productUnitId));
        }
    }

    private static void ValidateDetails(
        string name,
        string code,
        decimal purchasePrice,
        decimal salePrice)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Product name is required.",
                nameof(name));
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException(
                "Product code is required.",
                nameof(code));
        }

        if (purchasePrice < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(purchasePrice),
                "Purchase price cannot be negative.");
        }

        if (salePrice < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(salePrice),
                "Sale price cannot be negative.");
        }
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
