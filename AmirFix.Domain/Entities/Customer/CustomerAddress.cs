namespace AmirFix.Domain.Entities.Customer;

public class CustomerAddress : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public string Title { get; private set; } = null!; 
    public string Address { get; private set; } = null!; 
    public string? PostalCode { get; private set; }
    public bool IsDefault { get; private set; }
    public Customer Customer { get; private set; } = null!;
    private CustomerAddress() { }

    private CustomerAddress(Guid customerId, string title, string address, string? postalCode, bool isDefault)
    {
        CustomerId = customerId;
        Title = title;
        Address = address;
        PostalCode = postalCode;
        IsDefault = isDefault;

    }
    public static CustomerAddress Create(
        Guid customerId,
        string title,
        string address,
        string? postalCode = null,
        bool isDefault = false)
    {
        var customerAddress = new CustomerAddress(
            customerId,
            title,
            address,
            postalCode,
            isDefault
            );
        customerAddress.MarkAsCreated();

        return customerAddress;
        }
    public void Update(
        string title, 
        string address, 
        string? postalCode, 
        bool isDefault) 
    { 
        Title = title; 
        Address = address; 
        PostalCode = postalCode; 
        IsDefault = isDefault;

        MarkAsUpdated();
    }
}