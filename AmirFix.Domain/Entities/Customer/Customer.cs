
namespace AmirFix.Domain.Entities.Customer;

public class Customer : BaseEntity
{
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string? NationalCode { get; private set; }
    public string? MobileNumber { get; private set; }
    public string? HomePhoneNumber { get; private set; }
    public string? Email { get; private set; }
    public string? Notes { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<CustomerAddress> CustomerAddresses { get; private set; }
    private Customer() { }

    private Customer(
        string firstName,
        string lastName,
        string? nationalCode,
        string? mobileNumber,
        string? homePhoneNumber,
        string? email,
        string? notes)
    {
        FirstName = firstName;
        LastName = lastName;
        NationalCode = nationalCode;
        MobileNumber = mobileNumber;
        HomePhoneNumber = homePhoneNumber;
        Email = email;
        Notes = notes;
        IsActive = true;
    }

    public static Customer Create(
        string firstName,
        string lastName,
        string? nationalCode = null,
        string? mobileNumber = null,
        string? homePhoneNumber = null,
        string? email = null,
        string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.", nameof(lastName));

        return new Customer(
            firstName.Trim(),
            lastName.Trim(),
            nationalCode?.Trim(),
            mobileNumber?.Trim(),
            homePhoneNumber?.Trim(),
            email?.Trim(),
            notes?.Trim());
    }

    public void Update(
        string firstName,
        string lastName,
        string? nationalCode,
        string? mobileNumber,
        string? homePhoneNumber,
        string? email,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.", nameof(lastName));

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        NationalCode = nationalCode?.Trim();
        MobileNumber = mobileNumber?.Trim();
        HomePhoneNumber = homePhoneNumber?.Trim();
        Email = email?.Trim();
        Notes = notes?.Trim();

        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;

        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;

        MarkAsUpdated();
    }
}