using AmirFix.Domain.Entities.Finance;

namespace AmirFix.Application.Abstractions.Persistence;

public interface IFinanceAccountTransactionRepository
{
    Task<IReadOnlyList<FinanceAccountTransaction>> GetByAccountAsync(Guid accountId, DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
    Task AddAsync(FinanceAccountTransaction entity, CancellationToken cancellationToken = default);
}
