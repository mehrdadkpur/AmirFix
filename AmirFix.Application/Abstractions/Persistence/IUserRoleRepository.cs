
using AmirFix.Domain.Entities.Identity;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IUserRoleRepository
{
    Task<UserRole?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserRole>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(UserRole entity, CancellationToken cancellationToken = default);
    void Update(UserRole entity);
    void Remove(UserRole entity);
}