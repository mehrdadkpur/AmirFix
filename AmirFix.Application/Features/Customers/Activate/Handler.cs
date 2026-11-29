using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Customers.Common;
using MediatR;
namespace AmirFix.Application.Features.Customers.Activate;

public sealed class ActivateCustomerHandler : IRequestHandler<ActivateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public ActivateCustomerHandler(ICustomerRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
    public async Task<CustomerDto> Handle(ActivateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (customer == null)
        {
            throw new CustomerNotFoundException(request.Id);
        }

        customer.Activate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.ToDto();
    }
}