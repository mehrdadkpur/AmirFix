using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductUnits.Common;
using MediatR;

namespace AmirFix.Application.Features.ProductUnits.Update;

public sealed class UpdateProductUnitHandler : IRequestHandler<UpdateProductUnitCommand, ProductUnitDto>
{
    private readonly IProductUnitRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public UpdateProductUnitHandler(IProductUnitRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork;
    }
    public async Task<ProductUnitDto> Handle(UpdateProductUnitCommand request, CancellationToken cancellationToken)
    { 
        var productUnit = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (productUnit == null)
        {
            throw new ProductUnitNotFoundException(request.Id);
        }

        productUnit.Update(request.Name, request.Description);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return productUnit.ToDto();
    }
}