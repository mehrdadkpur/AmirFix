namespace AmirFix.Domain.Entities.Inventory;

public class Warehouse : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<Stock> Stocks { get; private set; }


    private Warehouse() { }

    private Warehouse(string name, string? description)
    {
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static Warehouse Create(
        string name,
        string? description = null)
    {
        ValidateName(name);

        var supplier = new Warehouse(
            name.Trim(),
            NormalizeOptionalValue(description));

        supplier.MarkAsCreated();

        return supplier;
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
            throw new ArgumentException(
                "Supplier name is required.",
                nameof(name));
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
