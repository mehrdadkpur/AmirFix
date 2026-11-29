using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.CustomerAddresses.Common;
using MediatR;
namespace AmirFix.Application.Features.CustomerAddresses.GetById;

public sealed class GetCustomerAddressesByIdHandler : IRequestHandler<GetCustomerAddressesByIdQuery, CustomerAddressDto>
{
    private readonly ICustomerAddressRepository _repository;
    public GetCustomerAddressesByIdHandler(ICustomerAddressRepository repository) 
    { 
        _repository = repository;
    } 
    public async Task<CustomerAddressDto> Handle(GetCustomerAddressesByIdQuery request, CancellationToken cancellationToken)
    {
        var customerAddress = await _repository.GetByIdAsync(request.Id,cancellationToken);

        if(customerAddress == null)
        {
            throw new CustomerAddressNotFoundException(request.Id);
        }

        return customerAddress.ToDto();

    }
}