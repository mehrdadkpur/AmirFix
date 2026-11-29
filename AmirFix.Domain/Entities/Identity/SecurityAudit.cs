
namespace AmirFix.Domain.Entities.Identity;

public class SecurityAudit : BaseEntity
{
    public Guid? UserId { get; private set; }
    public string Action { get; private set; } = null!;
    public string EntityName { get; private set; } = null!;
    public string? EntityId { get; private set; }
    public string? Details { get; private set; }

    public User? User { get; private set; }

    private SecurityAudit() { }

    public static SecurityAudit Create(
        Guid? userId,
        string action,
        string entityName,
        string? entityId = null,
        string? details = null)
        => new()
        {
            UserId = userId,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details
        };
}