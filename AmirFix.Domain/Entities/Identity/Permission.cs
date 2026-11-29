
namespace AmirFix.Domain.Entities.Identity;

public class Permission : BaseEntity
{
    public string Module { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    private Permission() { }

    private Permission(string module, string name, string? description)
    {
        Module = module;
        Name = name;
        Description = description;
    }

    public static Permission Create(
        string module,
        string name,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(module))
            throw new ArgumentException("Module is required.", nameof(module));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Permission name is required.", nameof(name));

        return new Permission(module.Trim(), name.Trim(), description?.Trim());
    }

    public void Update(string module, string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(module))
            throw new ArgumentException("Module is required.", nameof(module));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Permission name is required.", nameof(name));

        Module = module.Trim();
        Name = name.Trim();
        Description = description?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}