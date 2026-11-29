using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Suppliers.Common;
using MediatR;
namespace AmirFix.Application.Features.Suppliers.Deactivate;

public sealed class DeactivateSupplierHandler : IRequestHandler<DeactivateSupplierCommand, SupplierDto>
{
    private readonly ISupplierRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public DeactivateSupplierHandler(ISupplierRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
    public async Task<SupplierDto> Handle(DeactivateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (supplier == null)
        {
            throw new SupplierNotFoundException(request.Id);
        }

        supplier.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return supplier.ToDto();
    }
}