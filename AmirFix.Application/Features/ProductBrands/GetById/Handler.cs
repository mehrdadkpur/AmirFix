using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.ProductBrands.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductBrands.GetById;

public sealed class GetProductBrandByIdHandler : IRequestHandler<GetProductBrandByIdQuery, ProductUnitDto?>
{
    private readonly IProductBrandRepository _repository;
    public GetProductBrandByIdHandler(IProductBrandRepository repository)
    {
        _repository = repository;
    }
    public async Task<ProductUnitDto?> Handle(GetProductBrandByIdQuery request, CancellationToken cancellationToken)
    {
        var productBrand = await _repository.GetByIdAsync(request.Id, cancellationToken); 
        
        return productBrand?.ToDto(); 
    }
}