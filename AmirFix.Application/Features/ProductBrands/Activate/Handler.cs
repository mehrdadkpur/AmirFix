using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductBrands.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductBrands.Activate;

public sealed class ActivateProductBrandHandler : IRequestHandler<ActivateProductBrandCommand , ProductUnitDto>
{
    private readonly IProductBrandRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public ActivateProductBrandHandler(IProductBrandRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<ProductUnitDto> Handle(ActivateProductBrandCommand request, CancellationToken cancellationToken)
    {
        var productBrand = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (productBrand == null)
        {
            throw new ProductBrandNotFoundException(request.Id);
        }
         productBrand.Activate(); 
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return productBrand.ToDto();
    }
}