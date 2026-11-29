using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.ProductUnits.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductUnits.GetById;

public sealed class GetProductUnitByIdHandler : IRequestHandler<GetProductUnitByIdQuery, ProductUnitDto?>
{
    private readonly IProductUnitRepository _repository;
    public GetProductUnitByIdHandler(IProductUnitRepository repository)
    {
        _repository = repository;
    }
    public async Task<ProductUnitDto?> Handle(GetProductUnitByIdQuery request, CancellationToken cancellationToken)
    {
        var productUnit = await _repository.GetByIdAsync(request.Id, cancellationToken); 
        
        return productUnit?.ToDto(); 
    }
}