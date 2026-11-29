using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductCategories.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductCategories.GetById;

public sealed class GetProductCategoryByIdHandler : IRequestHandler<GetProductCategoryByIdQuery, ProductCategoryDto>
{
    private readonly IProductCategoryRepository _repository;
    public GetProductCategoryByIdHandler(IProductCategoryRepository repository) 
    { 
        _repository = repository; 
    }
    public async Task<ProductCategoryDto> Handle(GetProductCategoryByIdQuery request, CancellationToken cancellationToken)
    { 
        var productCategory = await _repository.GetByIdAsync(request.Id, cancellationToken);
        
        if (productCategory == null)
        {
            throw new ProductCategoryNotFoundException(request.Id);
        }
        
        return productCategory.ToDto(); 
    }
}