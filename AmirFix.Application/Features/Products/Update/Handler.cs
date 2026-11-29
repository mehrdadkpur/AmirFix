using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Products.Common;
using MediatR;
namespace AmirFix.Application.Features.Products.Update;

public sealed class UpdateProductHandler : IRequestHandler<UpdateProductCommand , ProductDto>
{
    private readonly IProductRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public UpdateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken) 
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if(product == null)
        {
            throw new ProductNotFoundException(request.Id);
        }
        product.Update(
            request.ProductCategoryId, 
            request.ProductBrandId, 
            request.ProductUnitId, 
            request.Name, 
            request.Code,
            request.Barcode, 
            request.PurchasePrice,
            request.SalePrice, 
            request.Description
            ); 
         await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product.ToDto();
    }
}