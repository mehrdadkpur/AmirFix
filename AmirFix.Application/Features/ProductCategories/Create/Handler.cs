using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductCategories.Common;
using AmirFix.Domain.Entities.Catalog;
using MediatR;
namespace AmirFix.Application.Features.ProductCategories.Create;

public sealed class CreateProductCategoryHandler : IRequestHandler<CreateProductCategoryCommand, ProductCategoryDto>
{
    private readonly IProductCategoryRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public CreateProductCategoryHandler(IProductCategoryRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<ProductCategoryDto> Handle(CreateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var existName = await _repository.ExistsCategoryNameAsync(request.Name, cancellationToken);

        if (!existName)
        {
            throw new DuplicateProductCategoryNameException(request.Name);
        }

        var productCategory = ProductCategory.Create(request.Name, request.Description); 
        
        await _repository.AddAsync(productCategory, cancellationToken); 
        
        await _unitOfWork.SaveChangesAsync(cancellationToken); 
        
        return productCategory.ToDto();
    }
}