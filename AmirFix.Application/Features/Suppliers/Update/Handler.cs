using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Suppliers.Common;
using MediatR;
namespace AmirFix.Application.Features.Suppliers.Update;

public sealed class UpdateSupplierHandler : IRequestHandler<UpdateSupplierCommand , SupplierDto>
{
    private readonly ISupplierRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public UpdateSupplierHandler(ISupplierRepository repository, IUnitOfWork unitOfWork) 
    {
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<SupplierDto> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await _repository.GetByIdAsync(request.Id, cancellationToken); 

        if (supplier == null)
        {
            throw new SupplierNotFoundException(request.Id);
        }
        
        supplier.Update(request.Name, request.Description); 
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    
        return supplier.ToDto();
    }
}