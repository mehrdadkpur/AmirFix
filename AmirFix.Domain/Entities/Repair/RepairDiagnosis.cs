namespace AmirFix.Domain.Entities.Repair;

public class RepairDiagnosis : BaseEntity
{

    public Guid RepairOrderId { get; private set; }
    public string Description { get; private set; } = null!; public string? TechnicianNotes { get; private set; }
    public decimal EstimatedLaborAmount { get; private set; }
    public bool IsApproved { get; private set; }
    private RepairDiagnosis() { }
    public static RepairDiagnosis Create(Guid order, string description, string? notes = null, decimal labor = 0) => new() { RepairOrderId = order, Description = description, TechnicianNotes = notes, EstimatedLaborAmount = labor };
    public void Approve() { IsApproved = true; UpdatedAt = DateTime.UtcNow; }

}