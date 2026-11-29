
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Suppliers.Common;
using MediatR;
namespace AmirFix.Application.Features.Suppliers.GetAll;

public sealed class GetAllSuppliersHandler : IRequestHandler<GetAllSuppliersQuery, IReadOnlyList<SupplierDto>>
{
    private readonly ISupplierRepository _repository;
    public GetAllSuppliersHandler(ISupplierRepository repository) 
    {
        _repository = repository;
    }
    public async Task<IReadOnlyList<SupplierDto>> Handle(GetAllSuppliersQuery request, CancellationToken cancellationToken)
    {
        var suppliers = await _repository.GetAllAsync(cancellationToken);
        
        return suppliers.Select(x => x.ToDto()).ToList();
    }
}