using AmirFix.Application.Features.CustomerAddresses.Common;
using MediatR;
namespace AmirFix.Application.Features.CustomerAddresses.Update;

public sealed record UpdateCustomerAddressCommand(
    Guid Id, 
    string Title, 
    string Address, 
    string? PostalCode, 
    bool IsDefault) : IRequest<CustomerAddressDto>;
