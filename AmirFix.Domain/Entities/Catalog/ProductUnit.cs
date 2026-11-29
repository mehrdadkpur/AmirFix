
namespace AmirFix.Domain.Entities.Catalog;

public class ProductUnit : BaseEntity
{
    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public ICollection<Product> Products { get; private set; } = new List<Product>();

    private ProductUnit()
    {
    }

    private ProductUnit(
        string name,
        string? description)
    {
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static ProductUnit Create(
        string name,
        string? description = null)
    {
        ValidateName(name);

        return new ProductUnit(
            name.Trim(),
            NormalizeOptionalValue(description));
    }

    public void Update(
        string name,
        string? description)
    {
        ValidateName(name);

        Name = name.Trim();
        Description = NormalizeOptionalValue(description);

        MarkAsUpdated();
    }

    public void Activate()
    {
        if (IsActive)
        {
            return;
        }

        IsActive = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        MarkAsUpdated();
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Product category name is required.",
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
