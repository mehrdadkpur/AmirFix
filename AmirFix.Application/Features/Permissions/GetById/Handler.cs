
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Permissions.Common;
using MediatR;
namespace AmirFix.Application.Features.Permissions.GetById;

public sealed class GetPermissionByIdHandler : IRequestHandler<GetPermissionByIdQuery, PermissionDto?>
{
    private readonly IPermissionRepository _repository;
    public GetPermissionByIdHandler(IPermissionRepository repository) => _repository = repository;
    public async Task<PermissionDto?> Handle(GetPermissionByIdQuery request, CancellationToken ct)
    { var entity = await _repository.GetByIdAsync(request.Id, ct); return entity?.ToResponse(); }
}