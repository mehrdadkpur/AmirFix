using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IIncomeRepository
{
    Task<Income?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Income>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Income entity, CancellationToken cancellationToken = default);
    void Update(Income entity);
    void Remove(Income entity);
}