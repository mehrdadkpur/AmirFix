using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.RolePermissions.Remove;

public sealed class RemoveRolePermissionHandler : IRequestHandler<RemoveRolePermissionCommand> { private readonly IRolePermissionRepository _r; private readonly IUnitOfWork _u; public RemoveRolePermissionHandler(IRolePermissionRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(RemoveRolePermissionCommand x, CancellationToken ct) { var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Role permission not found."); _r.Remove(e); await _u.SaveChangesAsync(ct); } }
