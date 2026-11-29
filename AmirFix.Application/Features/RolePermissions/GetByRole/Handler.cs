using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.RolePermissions.GetByRole;

public sealed class GetRolePermissionsHandler : IRequestHandler<GetRolePermissionsQuery, IReadOnlyList<Guid>> { private readonly IRolePermissionRepository _r; public GetRolePermissionsHandler(IRolePermissionRepository r) => _r = r; public async Task<IReadOnlyList<Guid>> Handle(GetRolePermissionsQuery x, CancellationToken ct) => (await _r.GetAllAsync(ct)).Where(e => e.RoleId == x.RoleId).Select(e => e.PermissionId).ToList(); }
