using AmirFix.Domain.Entities.Identity;
namespace AmirFix.Application.Abstractions.Persistence;

public interface ILoginHistoryRepository
{
    Task<LoginHistory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LoginHistory>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(LoginHistory entity, CancellationToken cancellationToken = default);
    void Update(LoginHistory entity);
    void Remove(LoginHistory entity);
}