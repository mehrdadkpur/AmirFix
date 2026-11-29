using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductCategories.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductCategories.Activate;

public sealed class ActivateProductCategoryHandler : IRequestHandler<ActivateProductCategoryCommand, ProductCategoryDto>
{
    private readonly IProductCategoryRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;

    public ActivateProductCategoryHandler(IProductCategoryRepository repository, IUnitOfWork unitOfWork) 
    {
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<ProductCategoryDto> Handle(ActivateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var productCategory = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (productCategory == null)
        {
            throw new ProductCategoryNotFoundException(request.Id);
        }
        productCategory.Activate(); 

        await _unitOfWork.SaveChangesAsync(cancellationToken); 

        return productCategory.ToDto();
    }
}