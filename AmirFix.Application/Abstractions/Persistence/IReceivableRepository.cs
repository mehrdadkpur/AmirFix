
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IReceivableRepository
{
    Task<Receivable?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Receivable>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Receivable entity, CancellationToken cancellationToken = default);
    void Update(Receivable entity);
    void Remove(Receivable entity);
}