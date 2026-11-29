using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Warehouses.Common;
using MediatR;
namespace AmirFix.Application.Features.Warehouses.GetById;

public sealed class GetWarehouseByIdHandler : IRequestHandler<GetWarehouseByIdQuery, WarehouseDto?>
{
    private readonly IWarehouseRepository _repository;
    public GetWarehouseByIdHandler(IWarehouseRepository repository) 
    { 
        _repository = repository;
    }
    public async Task<WarehouseDto?> Handle(GetWarehouseByIdQuery request, CancellationToken cancellation)
    { 
        var warehouse = await _repository.GetByIdAsync(request.Id, cancellation);
        
        if (warehouse == null)
        {
            throw new WarehouseNotFoundException(request.Id);
        }
        
        return warehouse?.ToDto();
    }
}