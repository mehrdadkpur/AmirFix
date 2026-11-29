using AmirFix.Domain.Entities.Identity;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RefreshToken>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(RefreshToken entity, CancellationToken cancellationToken = default);
    void Update(RefreshToken entity);
    void Remove(RefreshToken entity);
}