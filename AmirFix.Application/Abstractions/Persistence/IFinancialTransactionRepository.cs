
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IFinancialTransactionRepository
{
    Task<FinancialTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FinancialTransaction>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(FinancialTransaction entity, CancellationToken cancellationToken = default);
    void Update(FinancialTransaction entity);
    void Remove(FinancialTransaction entity);
}