using MediatR;
namespace AmirFix.Application.Features.UserRoles.Assign;

public sealed record AssignUserRoleCommand(Guid UserId, Guid RoleId) : IRequest<Guid>;