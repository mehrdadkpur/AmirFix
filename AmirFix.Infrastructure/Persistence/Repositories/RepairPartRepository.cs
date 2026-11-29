using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class RepairPartRepository : IRepairPartRepository
{
    private readonly AmirFixDbContext _context;
    public RepairPartRepository(AmirFixDbContext context) => _context = context;
    public Task<RepairPart?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<RepairPart>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<RepairPart>> GetAllAsync(CancellationToken ct = default) => await _context.Set<RepairPart>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(RepairPart entity, CancellationToken ct = default) => await _context.Set<RepairPart>().AddAsync(entity, ct);
    public void Update(RepairPart entity) => _context.Set<RepairPart>().Update(entity);
    public void Remove(RepairPart entity) => _context.Set<RepairPart>().Remove(entity);
}