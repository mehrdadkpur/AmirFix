using MediatR;
namespace AmirFix.Application.Features.RolePermissions.GetByRole;

public sealed record GetRolePermissionsQuery(Guid RoleId) : IRequest<IReadOnlyList<Guid>>;
