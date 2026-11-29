using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.ProductCategories.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductCategories.GetAll;

public sealed class GetAllProductCategoriesHandler : IRequestHandler<GetAllProductCategoriesQuery, IReadOnlyList<ProductCategoryDto>>
{
    private readonly IProductCategoryRepository _repository;
    public GetAllProductCategoriesHandler(IProductCategoryRepository repository) 
    {
        _repository = repository;
    }
    public async Task<IReadOnlyList<ProductCategoryDto>> Handle(GetAllProductCategoriesQuery request, CancellationToken cancellationToken)
    {
        var productCategories = await _repository.GetAllAsync(cancellationToken);

        return productCategories.Select(x => x.ToDto()).ToList();
    }
}