using MediatR;
using AmirFix.Application.Features.Permissions.Common;
namespace AmirFix.Application.Features.Permissions.GetAll;

public sealed record GetAllPermissionsQuery() : IRequest<IReadOnlyList<PermissionDto>>;