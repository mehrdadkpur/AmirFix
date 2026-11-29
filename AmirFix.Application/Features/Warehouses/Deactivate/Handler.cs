using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Warehouses.Common;
using MediatR;
namespace AmirFix.Application.Features.Warehouses.Deactivate;

public sealed class DeactivateWarehouseHandler : IRequestHandler<DeactivateWarehouseCommand, WarehouseDto>
{
    private readonly IWarehouseRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public DeactivateWarehouseHandler(IWarehouseRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
    public async Task<WarehouseDto> Handle(DeactivateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (warehouse == null)
        {
            throw new WarehouseNotFoundException(request.Id);
        }
        warehouse.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return warehouse.ToDto();
    }
}