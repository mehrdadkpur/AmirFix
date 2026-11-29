
namespace AmirFix.Domain.Entities.Identity;

public class LoginHistory : BaseEntity
{
    public Guid? UserId { get; private set; }
    public DateTime LoginAt { get; private set; }
    public bool IsSuccessful { get; private set; }
    public string? IpAddress { get; private set; }

    public User? User { get; private set; }

    private LoginHistory() { }

    public static LoginHistory Create(
        Guid? userId,
        bool isSuccessful,
        string? ipAddress = null)
        => new()
        {
            UserId = userId,
            LoginAt = DateTime.UtcNow,
            IsSuccessful = isSuccessful,
            IpAddress = ipAddress
        };
}