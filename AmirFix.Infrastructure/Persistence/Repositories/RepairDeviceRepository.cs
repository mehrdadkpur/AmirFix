using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class RepairDeviceRepository : IRepairDeviceRepository
{
    private readonly AmirFixDbContext _context;
    public RepairDeviceRepository(AmirFixDbContext context) => _context = context;
    public Task<RepairDevice?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<RepairDevice>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<RepairDevice>> GetAllAsync(CancellationToken ct = default) => await _context.Set<RepairDevice>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(RepairDevice entity, CancellationToken ct = default) => await _context.Set<RepairDevice>().AddAsync(entity, ct);
    public void Update(RepairDevice entity) => _context.Set<RepairDevice>().Update(entity);
    public void Remove(RepairDevice entity) => _context.Set<RepairDevice>().Remove(entity);
}