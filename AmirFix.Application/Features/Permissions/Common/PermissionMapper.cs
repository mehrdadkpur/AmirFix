
using AmirFix.Domain.Entities.Identity;
using System.Security;
namespace AmirFix.Application.Features.Permissions.Common;

public static class PermissionMapper
{
    public static PermissionDto ToResponse(this Permission permission) => new(permission.Id,permission.Module, permission.Name , permission.Description );
}