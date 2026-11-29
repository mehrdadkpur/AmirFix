using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Customers.Common;
using AmirFix.Domain.Entities.Customer;
using MediatR;
namespace AmirFix.Application.Features.Customers.Create;

public sealed class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public CreateCustomerHandler(ICustomerRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<CustomerDto> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = Customer.Create(
            request.FirstName, 
            request.LastName, 
            request.NationalCode, 
            request.MobileNumber, 
            request.HomePhoneNumber, 
            request.Email, 
            request.Notes
            ); 
        
        await _repository.AddAsync(customer, cancellationToken); 
        
        await _unitOfWork.SaveChangesAsync(cancellationToken); 
        
        return customer.ToDto();
    }
}