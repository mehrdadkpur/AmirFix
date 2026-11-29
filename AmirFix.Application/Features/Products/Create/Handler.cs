using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Products.Common;
using AmirFix.Domain.Entities.Catalog;
using MediatR;
namespace AmirFix.Application.Features.Products.Create;

public sealed class CreateProductHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public CreateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken) 
    { 
        var existName = await _repository.ExistsProductNameAsync(request.Name , cancellationToken);
        if (existName)
        {
            throw new DuplicateProductNameException(request.Name);
        }

        var existBarcode = await _repository.ExistsProductBarcodeAsync(request.Barcode, cancellationToken);
        if (existBarcode)
        {
            throw new DuplicateProductBarcodeException(request.Barcode);
        }

        var existCode = await _repository.ExistsProductCodeAsync(request.Code, cancellationToken);
        if (existCode)
        {
            throw new DuplicateProductCodeException(request.Code);
        }

        var product = Product.Create(
            request.ProductCategoryId, 
            request.ProductBrandId, 
            request.ProductUnitId, 
            request.Name, 
            request.Code, 
            request.Barcode, 
            request.PurchasePrice, 
            request.SalePrice, 
            request.Description); 

        await _repository.AddAsync(product, cancellationToken); 
        await _unitOfWork.SaveChangesAsync(cancellationToken); 
        return product.ToDto(); 
    }
}