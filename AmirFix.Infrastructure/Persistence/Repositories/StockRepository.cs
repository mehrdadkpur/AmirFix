using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;

namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class StockRepository : IStockRepository
{
    private readonly AmirFixDbContext _context;

    public StockRepository(AmirFixDbContext context)
    {
        _context = context;
    }

    public Task<Stock?> GetByWarehouseAndProductAsync(
        Guid warehouseId,
        Guid productId,
        CancellationToken cancellationToken)
    {
        return _context.Stocks.FirstOrDefaultAsync(
            x => x.WarehouseId == warehouseId &&
                 x.ProductId == productId,
            cancellationToken);
    }

    public async Task AddAsync(Stock stock, CancellationToken cancellationToken)
    {
        await _context.Stocks.AddAsync(stock, cancellationToken);
    }

    public async Task<IReadOnlyList<Stock>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Stocks.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<Stock?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.Stocks.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Stock>> GetReportAsync(
        Guid? warehouseId,
        Guid? productId,
        bool belowMinimumOnly,
        CancellationToken cancellationToken)
    {
        var query = _context.Stocks
            .AsNoTracking()
            .Include(x => x.Warehouse)
            .Include(x => x.Product)
            .AsQueryable();

        if (warehouseId.HasValue)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);

        if (productId.HasValue)
            query = query.Where(x => x.ProductId == productId.Value);

        if (belowMinimumOnly)
            query = query.Where(x => x.Quantity <= x.MinimumQuantity);

        return await query
            .OrderBy(x => x.Warehouse.Name)
            .ThenBy(x => x.Product.Name)
            .ToListAsync(cancellationToken);
    }
}
