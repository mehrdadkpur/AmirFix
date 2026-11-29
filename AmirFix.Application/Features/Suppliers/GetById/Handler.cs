using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Suppliers.Common;
using MediatR;
namespace AmirFix.Application.Features.Suppliers.GetById;

public sealed class GetSupplierByIdHandler : IRequestHandler<GetSupplierByIdQuery, SupplierDto?>
{
    private readonly ISupplierRepository _repository;
    public GetSupplierByIdHandler(ISupplierRepository repository) 
    { 
        _repository = repository;
    }
    public async Task<SupplierDto?> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
    { 
        var supplier = await _repository.GetByIdAsync(request.Id, cancellationToken); 

        if(supplier == null)
        {
            throw new SupplierNotFoundException(request.Id);
        }
        
        return supplier?.ToDto(); 
    }
}