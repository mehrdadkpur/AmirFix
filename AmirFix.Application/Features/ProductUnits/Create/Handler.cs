using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.ProductUnits.Common;
using AmirFix.Domain.Entities.Catalog;
using MediatR;

namespace AmirFix.Application.Features.ProductUnits.Create;

public sealed class CreateProductUnitHandler : IRequestHandler<CreateProductUnitCommand, ProductUnitDto>
{
    private readonly IProductUnitRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public CreateProductUnitHandler(IProductUnitRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<ProductUnitDto> Handle(CreateProductUnitCommand request, CancellationToken cancellationToken)
    {
        var existsUnit = await _repository.ExistsUnitNameAsync(request.Name, cancellationToken);

        if (existsUnit)
        {
            throw new DuplicateProductUnitNameException(request.Name);
        }

        var productUnit = ProductUnit.Create(request.Name, request.Description);
        
        await _repository.AddAsync(productUnit, cancellationToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return productUnit.ToDto();
    }
}