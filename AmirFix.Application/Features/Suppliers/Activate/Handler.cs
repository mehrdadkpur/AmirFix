using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Suppliers.Common;
using MediatR;
namespace AmirFix.Application.Features.Suppliers.Activate;

public sealed class ActivateSupplierHandler : IRequestHandler<ActivateSupplierCommand , SupplierDto>
{
    private readonly ISupplierRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public ActivateSupplierHandler(ISupplierRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<SupplierDto> Handle(ActivateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (supplier == null)
        {
            throw new SupplierNotFoundException(request.Id);
        }

        supplier.Activate();  

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return supplier.ToDto();
    }
}