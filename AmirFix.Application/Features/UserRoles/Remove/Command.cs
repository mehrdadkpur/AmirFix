using MediatR;
namespace AmirFix.Application.Features.UserRoles.Remove;

public sealed record RemoveUserRoleCommand(Guid Id) : IRequest;