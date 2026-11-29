using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductUnits.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductUnits.Deactivate;

public sealed class DeactivateProductUnitHandler : IRequestHandler<DeactivateProductUnitCommand, ProductUnitDto>
{
    private readonly IProductUnitRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public DeactivateProductUnitHandler(IProductUnitRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<ProductUnitDto> Handle(DeactivateProductUnitCommand request, CancellationToken cancellationToken)
    {
        var productUnit = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (productUnit == null)
        {
            throw new ProductUnitNotFoundException(request.Id);
        }
         productUnit.Deactivate(); 
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return productUnit.ToDto();
    }
}