using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class StockAdjustmentRepository : IStockAdjustmentRepository
{
    private readonly AmirFixDbContext _context;
    public StockAdjustmentRepository(AmirFixDbContext context) => _context = context;
    public Task<StockAdjustment?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<StockAdjustment>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<StockAdjustment>> GetAllAsync(CancellationToken ct = default) => await _context.Set<StockAdjustment>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(StockAdjustment entity, CancellationToken ct = default) => await _context.Set<StockAdjustment>().AddAsync(entity, ct);
    public void Update(StockAdjustment entity) => _context.Set<StockAdjustment>().Update(entity);
    public void Remove(StockAdjustment entity) => _context.Set<StockAdjustment>().Remove(entity);
}