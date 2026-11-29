using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.CustomerAddresses.Common;
using AmirFix.Domain.Entities.Customer;
using MediatR;
namespace AmirFix.Application.Features.CustomerAddresses.Create;

public sealed class CreateCustomerAddressHandler : IRequestHandler<CreateCustomerAddressCommand, CustomerAddressDto> 
{ 
    private readonly ICustomerAddressRepository _repository; 
    private readonly IUnitOfWork _unitOfWork; 
    
    public CreateCustomerAddressHandler(ICustomerAddressRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    } 
    public async Task<CustomerAddressDto> Handle(CreateCustomerAddressCommand request, CancellationToken cancellationToken) 
    { 
        var existAddress = await _repository.ExistsAddressTitle(request.Title, cancellationToken);

        if (existAddress)
        {
            throw new DuplicateCustomerAddressException(request.Title);
        }
            
        var customerAddress = CustomerAddress.Create(request.CustomerId, request.Title, request.Address, request.PostalCode, request.IsDefault); 
        
        await _repository.AddAsync(customerAddress, cancellationToken); 
        
        await _unitOfWork.SaveChangesAsync(cancellationToken); 

        return customerAddress.ToDto(); 
    } 
}
