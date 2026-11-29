using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.ProductBrands.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductBrands.GetAll;

public sealed class GetAllProductBrandsHandler : IRequestHandler<GetAllProductBrandsQuery, IReadOnlyList<ProductUnitDto>>
{
    private readonly IProductBrandRepository _repository;
    public GetAllProductBrandsHandler(IProductBrandRepository repository) 
    { 
        _repository = repository; 
    }
    public async Task<IReadOnlyList<ProductUnitDto>> Handle(GetAllProductBrandsQuery request, CancellationToken cancellationToken)
    {
        var productBrands = await _repository.GetAllAsync(cancellationToken);

        return productBrands.Select(x => x.ToDto()).ToList();
    }
}