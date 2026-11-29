using MediatR;
namespace AmirFix.Application.Features.UserRoles.GetByUser;

public sealed record GetUserRolesQuery(Guid UserId) : IRequest<IReadOnlyList<Guid>>;