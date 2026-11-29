
namespace AmirFix.Domain.Entities.Identity;

public class User : BaseEntity
{
    public string PhoneNumber { get; private set; } = null!;

    public string PasswordHash { get; private set; } = null!;

    public string FirstName { get; private set; } = null!;

    public string LastName { get; private set; } = null!;

    public string? NationalCode { get; private set; }

    public string? HomePhoneNumber { get; private set; }

    public string? Email { get; private set; }

    public string? Address { get; private set; }

    public bool IsActive { get; private set; }

    private User()
    {
    }

    private User(
        string phoneNumber,
        string passwordHash,
        string firstName,
        string lastName,
        string? nationalCode,
        string? homePhoneNumber,
        string? email,
        string? address)
    {
        PhoneNumber = phoneNumber;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        NationalCode = nationalCode;
        HomePhoneNumber = homePhoneNumber;
        Email = email;
        Address = address;
        IsActive = true;
    }

    public static User Create(
        string phoneNumber,
        string passwordHash,
        string firstName,
        string lastName,
        string? nationalCode = null,
        string? homePhoneNumber = null,
        string? email = null,
        string? address = null)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException(
                "Phone number is required.",
                nameof(phoneNumber));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException(
                "Password hash is required.",
                nameof(passwordHash));

        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException(
                "First name is required.",
                nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException(
                "Last name is required.",
                nameof(lastName));

        return new User(
            phoneNumber.Trim(),
            passwordHash,
            firstName.Trim(),
            lastName.Trim(),
            nationalCode?.Trim(),
            homePhoneNumber?.Trim(),
            email?.Trim(),
            address?.Trim());
    }

    public void Update(
        string firstName,
        string lastName,
        string? nationalCode,
        string? homePhoneNumber,
        string? email,
        string? address)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException(
                "First name is required.",
                nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException(
                "Last name is required.",
                nameof(lastName));

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        NationalCode = nationalCode?.Trim();
        HomePhoneNumber = homePhoneNumber?.Trim();
        Email = email?.Trim();
        Address = address?.Trim();

        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangePassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException(
                "Password hash is required.",
                nameof(passwordHash));

        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}