using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class RepairServiceRepository : IRepairServiceRepository
{
    private readonly AmirFixDbContext _context;
    public RepairServiceRepository(AmirFixDbContext context) => _context = context;
    public Task<RepairService?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<RepairService>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<RepairService>> GetAllAsync(CancellationToken ct = default) => await _context.Set<RepairService>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(RepairService entity, CancellationToken ct = default) => await _context.Set<RepairService>().AddAsync(entity, ct);
    public void Update(RepairService entity) => _context.Set<RepairService>().Update(entity);
    public void Remove(RepairService entity) => _context.Set<RepairService>().Remove(entity);
}