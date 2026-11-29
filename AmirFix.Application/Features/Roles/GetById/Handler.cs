using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Roles.Common;
using MediatR;
namespace AmirFix.Application.Features.Roles.GetById;

public sealed class GetRoleByIdHandler : IRequestHandler<GetRoleByIdQuery, RoleDto?>
{
    private readonly IRoleRepository _repository;
    public GetRoleByIdHandler(IRoleRepository repository) => _repository = repository;
    public async Task<RoleDto?> Handle(GetRoleByIdQuery request, CancellationToken ct)
    { var entity = await _repository.GetByIdAsync(request.Id, ct); return entity?.ToResponse(); }
}