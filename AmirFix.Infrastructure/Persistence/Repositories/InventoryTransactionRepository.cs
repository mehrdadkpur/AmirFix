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

    public async Task AddAsync(
        InventoryTransaction transaction,
        CancellationToken cancellationToken)
    {
        await _context.InventoryTransactions.AddAsync(transaction, cancellationToken);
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

    public async Task<IReadOnlyList<InventoryTransaction>> GetReportAsync(
        Guid? warehouseId,
        Guid? productId,
        InventoryTransactionType? type,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken)
    {
        var query = _context.InventoryTransactions
            .AsNoTracking()
            .AsQueryable();

        if (warehouseId.HasValue)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);

        if (productId.HasValue)
            query = query.Where(x => x.ProductId == productId.Value);

        if (type.HasValue)
            query = query.Where(x => x.Type == type.Value);

        if (from.HasValue)
            query = query.Where(x => x.CreatedAt >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.CreatedAt <= to.Value);

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}
