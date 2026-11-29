
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Roles.Common;
using MediatR;
namespace AmirFix.Application.Features.Roles.GetAll;

public sealed class GetAllRolesHandler : IRequestHandler<GetAllRolesQuery, IReadOnlyList<RoleDto>>
{
    private readonly IRoleRepository _repository; public GetAllRolesHandler(IRoleRepository repository) => _repository = repository;
    public async Task<IReadOnlyList<RoleDto>> Handle(GetAllRolesQuery request, CancellationToken ct) => (await _repository.GetAllAsync(ct)).Select(x => x.ToResponse()).ToList();
}