
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Warehouses.Common;
using MediatR;
namespace AmirFix.Application.Features.Warehouses.Activate;

public sealed class ActivateWarehouseHandler : IRequestHandler<ActivateWarehouseCommand , WarehouseDto>
{
    private readonly IWarehouseRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public ActivateWarehouseHandler(IWarehouseRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork; 
    }
    public async Task<WarehouseDto> Handle(ActivateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (warehouse == null)
        {
            throw new WarehouseNotFoundException(request.Id);
        }
        warehouse.Activate(); 

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return warehouse.ToDto();
    }
}