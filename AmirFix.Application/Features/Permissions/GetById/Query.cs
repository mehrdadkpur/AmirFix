
using MediatR;
using AmirFix.Application.Features.Permissions.Common;
namespace AmirFix.Application.Features.Permissions.GetById;

public sealed record GetPermissionByIdQuery(Guid Id) : IRequest<PermissionDto?>;