using MediatR;
using AmirFix.Application.Features.Roles.Common;
namespace AmirFix.Application.Features.Roles.GetAll;

public sealed record GetAllRolesQuery() : IRequest<IReadOnlyList<RoleDto>>;