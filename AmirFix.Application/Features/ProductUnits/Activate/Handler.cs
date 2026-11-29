using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductUnits.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductUnits.Activate;

public sealed class ActivateProductUnitHandler : IRequestHandler<ActivateProductUnitCommand, ProductUnitDto>
{
    private readonly IProductUnitRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public ActivateProductUnitHandler(IProductUnitRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<ProductUnitDto> Handle(ActivateProductUnitCommand request, CancellationToken cancellationToken)
    {
        var productUnit = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (productUnit == null)
        {
            throw new ProductUnitNotFoundException(request.Id);
        }
         productUnit.Activate(); 
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return productUnit.ToDto();
    }
}