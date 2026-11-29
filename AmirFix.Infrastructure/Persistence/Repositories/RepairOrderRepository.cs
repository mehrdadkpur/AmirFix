using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class RepairOrderRepository : IRepairOrderRepository
{
    private readonly AmirFixDbContext _context;
    public RepairOrderRepository(AmirFixDbContext context) => _context = context;
    public Task<RepairOrder?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<RepairOrder>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<RepairOrder>> GetAllAsync(CancellationToken ct = default) => await _context.Set<RepairOrder>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(RepairOrder entity, CancellationToken ct = default) => await _context.Set<RepairOrder>().AddAsync(entity, ct);
    public void Update(RepairOrder entity) => _context.Set<RepairOrder>().Update(entity);
    public void Remove(RepairOrder entity) => _context.Set<RepairOrder>().Remove(entity);
}