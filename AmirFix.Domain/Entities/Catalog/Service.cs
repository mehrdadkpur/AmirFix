namespace AmirFix.Domain.Entities.Catalog;
public class Service : BaseEntity
{
    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    private Service()
    {
    }

    private Service(string name, string? description)
    {
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static Service Create(
        string name,
        string? description = null)
    {
        ValidateName(name);

        var service = new Service(
            name.Trim(),
            NormalizeOptionalValue(description));

        service.MarkAsCreated();

        return service;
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
                "Service name is required.",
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
