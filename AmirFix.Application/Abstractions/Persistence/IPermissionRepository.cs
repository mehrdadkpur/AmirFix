using AmirFix.Domain.Entities.Identity;
using System.Security;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IPermissionRepository
{
    Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Permission>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Permission entity, CancellationToken cancellationToken = default);
    void Update(Permission entity);
    void Remove(Permission entity);
}