using MediatR;
using AmirFix.Application.Features.CustomerAddresses.Common;
namespace AmirFix.Application.Features.CustomerAddresses.GetAll;

public sealed record GetAllCustomerAddressesQuery() : IRequest<IReadOnlyList<CustomerAddressDto>>;
