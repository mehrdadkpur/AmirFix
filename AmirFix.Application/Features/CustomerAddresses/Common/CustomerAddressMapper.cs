using AmirFix.Domain.Entities.Customer;

namespace AmirFix.Application.Features.CustomerAddresses.Common;

public static class CustomerContactMapper
{
    public static CustomerAddressDto ToDto(this CustomerAddress customerAddress)
    {
        return new CustomerAddressDto(
            customerAddress.Id,
            customerAddress.CustomerId , 
            customerAddress.Title , 
            customerAddress.Address , 
            customerAddress?.PostalCode , 
            customerAddress.IsDefault);
    }
}