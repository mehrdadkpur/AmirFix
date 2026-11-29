using AmirFix.Application.Features.CustomerAddresses.Common;
using MediatR;
namespace AmirFix.Application.Features.CustomerAddresses.Delete;

public sealed record DeleteCustomerAddressCommand(Guid Id) : IRequest<CustomerAddressDto>;
