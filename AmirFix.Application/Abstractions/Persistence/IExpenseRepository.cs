using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IExpenseRepository
{
    Task<Expense?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Expense>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Expense entity, CancellationToken cancellationToken = default);
    void Update(Expense entity);
    void Remove(Expense entity);
}