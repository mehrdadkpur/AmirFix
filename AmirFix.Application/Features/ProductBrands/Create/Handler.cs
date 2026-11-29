using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductBrands.Common;
using AmirFix.Domain.Entities.Catalog;
using MediatR;

namespace AmirFix.Application.Features.ProductBrands.Create;

public sealed class CreateProductBrandHandler : IRequestHandler<CreateProductBrandCommand, ProductUnitDto>
{
    private readonly IProductBrandRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public CreateProductBrandHandler(IProductBrandRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<ProductUnitDto> Handle(CreateProductBrandCommand request, CancellationToken cancellationToken)
    {
        var existsBrand = await _repository.ExistsBrandNameAsync(request.Name, cancellationToken);

        if (existsBrand)
        {
            throw new DuplicateProductBrandNameException(request.Name);
        }

        var productBrand = ProductBrand.Create(request.Name, request.Description);
        
        await _repository.AddAsync(productBrand, cancellationToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return productBrand.ToDto();
    }
}