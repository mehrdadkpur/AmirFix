using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Suppliers.Common;
using AmirFix.Domain.Entities.Supplier;
using MediatR;

namespace AmirFix.Application.Features.Suppliers.Create;

public sealed class CreateSupplierHandler : IRequestHandler<CreateSupplierCommand, SupplierDto>
{
    private readonly ISupplierRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public CreateSupplierHandler(ISupplierRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; _unitOfWork = unitOfWork; 
    }
    public async Task<SupplierDto> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var existName = await _repository.ExistsSupplierNameAsync(request.Name, cancellationToken);

        if (existName)
        {
            throw new DuplicateSupplierNameException(request.Name);
        }
        var supplier = Supplier.Create(request.Name, request.Description);
        
        await _repository.AddAsync(supplier, cancellationToken); 

        await _unitOfWork.SaveChangesAsync(cancellationToken); 
        
        return supplier.ToDto();
    }
}