using MediatR;
namespace AmirFix.Application.Features.RolePermissions.Assign;

public sealed record AssignRolePermissionCommand(Guid RoleId, Guid PermissionId) : IRequest<Guid>;