using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.CustomerAddresses.Common;
using MediatR;
namespace AmirFix.Application.Features.CustomerAddresses.Delete;

public sealed class DeleteCustomerAddressHandler : IRequestHandler<DeleteCustomerAddressCommand , CustomerAddressDto> 
{
    private readonly ICustomerAddressRepository _repository; 
    private readonly IUnitOfWork _unitOfWork; 
    
    public DeleteCustomerAddressHandler(ICustomerAddressRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    } 
    
    public async Task<CustomerAddressDto> Handle(DeleteCustomerAddressCommand request, CancellationToken cancellationToken) 
    {
        var customerAddress = await _repository.GetByIdAsync(request.Id, cancellationToken);
        
        if (customerAddress == null)
        {
            throw new CustomerAddressNotFoundException(request.Id);
        }

        //await _repository.RemoveAsync(request.Id,cancellationToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken); 

        return customerAddress.ToDto();
    } 
}
