using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Customers.Common;
using MediatR;
namespace AmirFix.Application.Features.Customers.Deactivate;

public sealed class DeactivateCustomerHandler : IRequestHandler<DeactivateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public DeactivateCustomerHandler(ICustomerRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
    public async Task<CustomerDto> Handle(DeactivateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (customer == null)
        {
            throw new CustomerNotFoundException(request.Id);
        }

        customer.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.ToDto();
    }
}