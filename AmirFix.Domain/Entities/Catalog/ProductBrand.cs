namespace AmirFix.Domain.Entities.Catalog;

public class ProductBrand : BaseEntity
{
    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public ICollection<Product> Products { get; private set; } = new List<Product>();

    private ProductBrand()
    {
    }

    private ProductBrand(string name, string? description)
    {
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static ProductBrand Create(
        string name,
        string? description = null)
    {
        ValidateName(name);

        var brand = new ProductBrand(
            name.Trim(),
            NormalizeOptionalValue(description));

        brand.MarkAsCreated();

        return brand;
    }

    public void Update(string name, string? description)
    {
        ValidateName(name);

        Name = name.Trim();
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

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Product brand name is required.",
                nameof(name));
        }
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}