using AmirFix.Domain.Entities.Identity;
using System.Data;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Role entity, CancellationToken cancellationToken = default);
    void Update(Role entity);
    void Remove(Role entity);
}