
using AmirFix.Domain.Entities.Identity;
namespace AmirFix.Application.Abstractions.Persistence;

public interface ISecurityAuditRepository
{
    Task<SecurityAudit?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SecurityAudit>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(SecurityAudit entity, CancellationToken cancellationToken = default);
    void Update(SecurityAudit entity);
    void Remove(SecurityAudit entity);
}