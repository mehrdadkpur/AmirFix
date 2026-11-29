using MediatR;
using AmirFix.Application.Features.CustomerAddresses.Common;
namespace AmirFix.Application.Features.CustomerAddresses.GetByCustomerId;

public sealed record GetCustomerAddressesByCustomerIdQuery(Guid CustomerId) : IRequest<IReadOnlyList<CustomerAddressDto>>;
