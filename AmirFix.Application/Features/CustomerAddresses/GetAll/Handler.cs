using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.CustomerAddresses.Common;
using MediatR;
namespace AmirFix.Application.Features.CustomerAddresses.GetAll;

public sealed class GetAllCustomerAddressesHandler : IRequestHandler<GetAllCustomerAddressesQuery, IReadOnlyList<CustomerAddressDto>>
{
    private readonly ICustomerAddressRepository _repository;
    public GetAllCustomerAddressesHandler(ICustomerAddressRepository repository) 
    { 
        _repository = repository;
    } 
    public async Task<IReadOnlyList<CustomerAddressDto>> Handle(GetAllCustomerAddressesQuery request, CancellationToken cancellationToken)
    {
        var customerAddresses = await _repository.GetAllAsync(cancellationToken);

        return customerAddresses.Select(x => x.ToDto()).ToList();

    }
}