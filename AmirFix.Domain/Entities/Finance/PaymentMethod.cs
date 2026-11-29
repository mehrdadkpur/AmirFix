namespace AmirFix.Domain.Entities.Finance;

public class PaymentMethod : BaseEntity
{

    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    private PaymentMethod() { }
    private PaymentMethod(string name, string? description) { Name = name; Description = description; IsActive = true; }
    public static PaymentMethod Create(string name, string? description = null) { if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required."); return new PaymentMethod(name.Trim(), description?.Trim()); }
    public void Update(string name) { Name = name.Trim(); UpdatedAt = DateTime.UtcNow; }
    public void Activate() { IsActive = true; UpdatedAt = DateTime.UtcNow; }
    public void Deactivate() { IsActive = false; UpdatedAt = DateTime.UtcNow; }

}