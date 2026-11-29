
using AmirFix.Domain.Entities.Inventory;

namespace AmirFix.Application.Common.Interfaces.Repositories;

public interface IInventoryTransactionRepository
{
    Task AddAsync( InventoryTransaction transaction, CancellationToken cancellationToken);
}
