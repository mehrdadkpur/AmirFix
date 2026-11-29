using MediatR;
using AmirFix.Application.Features.Roles.Common;
namespace AmirFix.Application.Features.Roles.GetById;

public sealed record GetRoleByIdQuery(Guid Id) : IRequest<RoleDto?>;