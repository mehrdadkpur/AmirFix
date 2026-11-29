namespace AmirFix.Domain.Entities.Repair;

public class RepairDevice : BaseEntity
{

    public Guid RepairOrderId { get; private set; }
    public string DeviceType { get; private set; } = null!; public string? Brand { get; private set; }
    public string? Model { get; private set; }
    public string? SerialNumber { get; private set; }
    public string? CustomerDescription { get; private set; }
    public string? Accessories { get; private set; }
    private RepairDevice() { }
    public static RepairDevice Create(Guid order, string type, string? brand = null, string? model = null, string? serial = null, string? description = null, string? accessories = null) => new() { RepairOrderId = order, DeviceType = type, Brand = brand, Model = model, SerialNumber = serial, CustomerDescription = description, Accessories = accessories };
    public void Update(string type, string? brand, string? model, string? serial, string? description, string? accessories) { DeviceType = type; Brand = brand; Model = model; SerialNumber = serial; CustomerDescription = description; Accessories = accessories; UpdatedAt = DateTime.UtcNow; }

}