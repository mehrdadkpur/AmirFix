
namespace AmirFix.Domain.Entities.Supplier;

public class Supplier : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    private Supplier() { }

    private Supplier(string name, string? description)
    {
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static Supplier Create(
        string name,
        string? description = null)
    {
        ValidateName(name);

        var supplier = new Supplier(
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
