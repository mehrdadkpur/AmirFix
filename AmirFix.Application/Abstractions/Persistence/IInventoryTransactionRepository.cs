using AmirFix.Domain.Entities.Inventory;

namespace AmirFix.Application.Common.Interfaces.Repositories;

public interface IInventoryTransactionRepository
{
    Task AddAsync(InventoryTransaction transaction, CancellationToken cancellationToken);
    Task<IReadOnlyList<InventoryTransaction>> GetAllAsync(CancellationToken cancellationToken);
    Task<InventoryTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}