using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Warehouses.Common;
using MediatR;
namespace AmirFix.Application.Features.Warehouses.Update;

public sealed class UpdateWarehouseHandler : IRequestHandler<UpdateWarehouseCommand , WarehouseDto>
{
    private readonly IWarehouseRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public UpdateWarehouseHandler(IWarehouseRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<WarehouseDto> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (warehouse == null)
        {
            throw new WarehouseNotFoundException(request.Id);
        }
        
        warehouse.Update(request.Name, request.Description);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return warehouse.ToDto();
    }
}