using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Customers.Common;
using MediatR;
namespace AmirFix.Application.Features.Customers.Update;

public sealed class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand , CustomerDto>
{
    private readonly ICustomerRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public UpdateCustomerHandler(ICustomerRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork;
    }
    public async Task<CustomerDto> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (customer == null)
        {
            throw new CustomerNotFoundException(request.Id);
        }

         customer.Update(
             request.FirstName, 
             request.LastName, 
             request.NationalCode, 
             request.MobileNumber, 
             request.HomePhoneNumber, 
             request.Email, 
             request.Notes
             ); 

         await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return customer.ToDto();
    
    }
}