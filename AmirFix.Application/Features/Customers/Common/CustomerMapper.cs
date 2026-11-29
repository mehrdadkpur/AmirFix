using AmirFix.Domain.Entities.Customer;

namespace AmirFix.Application.Features.Customers.Common;

public static class CustomerMapper
{
    public static CustomerDto ToDto(this Customer customer)
    {
        return new CustomerDto(
            customer.Id,
            customer.FirstName , 
            customer.LastName , 
            customer.NationalCode , 
            customer.MobileNumber , 
            customer.HomePhoneNumber , 
            customer.Email , 
            customer.Notes , 
            customer.IsActive);
    }
}