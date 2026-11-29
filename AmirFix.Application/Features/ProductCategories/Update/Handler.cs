using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductCategories.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductCategories.Update;

public sealed class UpdateProductCategoryHandler : IRequestHandler<UpdateProductCategoryCommand , ProductCategoryDto>
{
    private readonly IProductCategoryRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public UpdateProductCategoryHandler(IProductCategoryRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<ProductCategoryDto> Handle(UpdateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var productCategory = await _repository.GetByIdAsync(request.Id, cancellationToken);
        {
            if (productCategory == null)
            {
                throw new ProductCategoryNotFoundException(request.Id);
            }

            productCategory.Update(request.Name, request.Description);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return productCategory.ToDto();
        }
    }
}