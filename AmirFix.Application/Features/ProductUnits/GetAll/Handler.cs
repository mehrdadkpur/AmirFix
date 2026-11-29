using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.ProductUnits.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductUnits.GetAll;

public sealed class GetAllProductUnitsHandler : IRequestHandler<GetAllProductUnitsQuery, IReadOnlyList<ProductUnitDto>>
{
    private readonly IProductUnitRepository _repository;
    public GetAllProductUnitsHandler(IProductUnitRepository repository) 
    { 
        _repository = repository; 
    }
    public async Task<IReadOnlyList<ProductUnitDto>> Handle(GetAllProductUnitsQuery request, CancellationToken cancellationToken)
    {
        var productUnits = await _repository.GetAllAsync(cancellationToken);

        return productUnits.Select(x => x.ToDto()).ToList();
    }
}