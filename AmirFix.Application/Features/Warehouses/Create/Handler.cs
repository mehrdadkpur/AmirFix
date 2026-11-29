using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Warehouses.Common;
using AmirFix.Domain.Entities.Inventory;
using MediatR;
namespace AmirFix.Application.Features.Warehouses.Create;

public sealed class CreateWarehouseHandler : IRequestHandler<CreateWarehouseCommand, WarehouseDto>
{
    private readonly IWarehouseRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public CreateWarehouseHandler(IWarehouseRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<WarehouseDto> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var existname = await _repository.ExistsWarehouseNameAsync(request.Name, cancellationToken);

        if (existname)
        {
            throw new DuplicateWarehouseException(request.Name);
        }

        var warehouse = Warehouse.Create(request.Name, request.Description);
        
        await _repository.AddAsync(warehouse, cancellationToken); 
        await _unitOfWork.SaveChangesAsync(cancellationToken); 
        return warehouse.ToDto();
    }
}