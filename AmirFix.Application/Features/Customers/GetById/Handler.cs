using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Customers.Common;
using MediatR;
namespace AmirFix.Application.Features.Customers.GetById;

public sealed class GetCustomerByIdHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto>
{
    private readonly ICustomerRepository _repository;
    public GetCustomerByIdHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }
    public async Task<CustomerDto> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    { 
        var customer = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if(customer == null)
        {
            throw new CustomerNotFoundException(request.Id);
        }

        return customer.ToDto(); 
    }
}