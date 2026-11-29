using AmirFix.Domain.Entities.Identity;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IRolePermissionRepository
{
    Task<RolePermission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RolePermission>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(RolePermission entity, CancellationToken cancellationToken = default);
    void Update(RolePermission entity);
    void Remove(RolePermission entity);
}