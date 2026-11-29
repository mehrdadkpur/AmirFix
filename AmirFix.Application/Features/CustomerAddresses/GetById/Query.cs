using MediatR;
using AmirFix.Application.Features.CustomerAddresses.Common;
namespace AmirFix.Application.Features.CustomerAddresses.GetById;

public sealed record GetCustomerAddressesByIdQuery(Guid Id) : IRequest<CustomerAddressDto>;
