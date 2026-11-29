using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;

namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class InventoryTransactionRepository : IInventoryTransactionRepository
{
    private readonly AmirFixDbContext _context;

    public InventoryTransactionRepository(AmirFixDbContext context)
    {
        _context = context;
    }

    public Task AddAsync(
        InventoryTransaction transaction,
        CancellationToken cancellationToken)
    {
        return _context.InventoryTransactions.AddAsync(
            transaction,
            cancellationToken).AsTask();
    }

    public async Task<IReadOnlyList<InventoryTransaction>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.InventoryTransactions
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<InventoryTransaction?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return _context.InventoryTransactions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}