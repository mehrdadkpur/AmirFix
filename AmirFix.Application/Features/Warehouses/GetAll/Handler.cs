using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Warehouses.Common;
using MediatR;
namespace AmirFix.Application.Features.Warehouses.GetAll;

public sealed class GetAllWarehousesHandler : IRequestHandler<GetAllWarehousesQuery, IReadOnlyList<WarehouseDto>>
{
    private readonly IWarehouseRepository _repository;
    public GetAllWarehousesHandler(IWarehouseRepository repository) 
    { 
        _repository = repository;
    }
    public async Task<IReadOnlyList<WarehouseDto>> Handle(GetAllWarehousesQuery request, CancellationToken cancellationToken)
    {
        var warehouses = await _repository.GetAllAsync(cancellationToken);

        return warehouses.Select(x => x.ToDto()).ToList();
    }
}