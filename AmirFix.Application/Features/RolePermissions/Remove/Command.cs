using MediatR;
namespace AmirFix.Application.Features.RolePermissions.Remove;

public sealed record RemoveRolePermissionCommand(Guid Id) : IRequest;