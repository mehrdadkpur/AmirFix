
using AmirFix.Domain.Entities.Identity;
using System.Data;
namespace AmirFix.Application.Features.Roles.Common;

public static class RoleMapper
{
    public static RoleDto ToResponse(this Role entity) => new(entity.Id, entity.Name, entity.IsActive);
}