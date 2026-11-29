
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using AmirFix.Infrastructure.Persistence;

namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class InventoryTransactionRepository : IInventoryTransactionRepository
{
    private readonly AmirFixDbContext _context;

    public InventoryTransactionRepository(AmirFixDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync( InventoryTransaction transaction, CancellationToken cancellationToken)
    {
        await _context.InventoryTransactions.AddAsync( transaction, cancellationToken);
    }
}
