using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductBrands.Common;
using MediatR;

namespace AmirFix.Application.Features.ProductBrands.Update;

public sealed class UpdateProductBrandHandler : IRequestHandler<UpdateProductBrandCommand , ProductUnitDto>
{
    private readonly IProductBrandRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public UpdateProductBrandHandler(IProductBrandRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork;
    }
    public async Task<ProductUnitDto> Handle(UpdateProductBrandCommand request, CancellationToken cancellationToken)
    { 
        var productBrand = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (productBrand == null)
        {
            throw new ProductBrandNotFoundException(request.Id);
        }
        
        productBrand.Update(request.Name, request.Description);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return productBrand.ToDto();
    }
}