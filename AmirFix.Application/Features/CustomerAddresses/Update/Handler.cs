using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.CustomerAddresses.Common;
using MediatR;
namespace AmirFix.Application.Features.CustomerAddresses.Update;

public sealed class UpdateCustomerAddressHandler : IRequestHandler<UpdateCustomerAddressCommand , CustomerAddressDto> 
{ 
    private readonly ICustomerAddressRepository _repository; 
    private readonly IUnitOfWork _unitOfWork; 
    
    public UpdateCustomerAddressHandler(ICustomerAddressRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    } 
    
    public async Task<CustomerAddressDto> Handle(UpdateCustomerAddressCommand request, CancellationToken cancellationToken) 
    {
        var customerAddress = await _repository.GetByIdAsync(request.Id, cancellationToken);
        
        if (customerAddress == null)
        {
            throw new CustomerAddressNotFoundException(request.Id);
        }
        
        customerAddress.Update(request.Title, request.Address, request.PostalCode, request.IsDefault); 
        
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return customerAddress.ToDto();
    } 
}
