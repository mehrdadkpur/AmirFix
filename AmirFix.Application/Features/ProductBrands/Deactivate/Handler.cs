using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductBrands.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductBrands.Deactivate;

public sealed class DeactivateProductBrandHandler : IRequestHandler<DeactivateProductBrandCommand, ProductUnitDto>
{
    private readonly IProductBrandRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public DeactivateProductBrandHandler(IProductBrandRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
    public async Task<ProductUnitDto> Handle(DeactivateProductBrandCommand request, CancellationToken cancellationToken)
    {
        var productBrand = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (productBrand == null)
        {
            throw new ProductBrandNotFoundException(request.Id);
        }
        productBrand.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return productBrand.ToDto();
    }
}