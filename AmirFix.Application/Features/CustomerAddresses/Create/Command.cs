using AmirFix.Application.Features.CustomerAddresses.Common;
using MediatR;
namespace AmirFix.Application.Features.CustomerAddresses.Create;

public sealed record CreateCustomerAddressCommand(
    Guid CustomerId, 
    string Title, 
    string Address, 
    string? PostalCode, 
    bool IsDefault) : IRequest<CustomerAddressDto>;
