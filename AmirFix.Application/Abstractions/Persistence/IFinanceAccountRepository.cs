using AmirFix.Domain.Entities.Finance;

namespace AmirFix.Application.Abstractions.Persistence;

public interface IFinanceAccountRepository
{
    Task<FinanceAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FinanceAccount>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(FinanceAccount entity, CancellationToken cancellationToken = default);
    void Update(FinanceAccount entity);
}
