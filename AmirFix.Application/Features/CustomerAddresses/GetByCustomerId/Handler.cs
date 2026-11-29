using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.CustomerAddresses.Common;
using MediatR;
namespace AmirFix.Application.Features.CustomerAddresses.GetByCustomerId;

public sealed class GetCustomerAddressesByCustomerIdHandler : IRequestHandler<GetCustomerAddressesByCustomerIdQuery, IReadOnlyList<CustomerAddressDto>>
{
    private readonly ICustomerAddressRepository _repository;
    public GetCustomerAddressesByCustomerIdHandler(ICustomerAddressRepository repository) 
    { 
        _repository = repository;
    } 
    public async Task<IReadOnlyList<CustomerAddressDto>> Handle(GetCustomerAddressesByCustomerIdQuery request, CancellationToken cancellationToken)
    {
        var customerAddresses = await _repository.GetByCustomerIdAsync(request.CustomerId,cancellationToken);

        return customerAddresses.Select(x => x.ToDto()).ToList();

    }
}