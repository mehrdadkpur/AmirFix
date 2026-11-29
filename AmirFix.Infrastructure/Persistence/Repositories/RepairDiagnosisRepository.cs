using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class RepairDiagnosisRepository : IRepairDiagnosisRepository
{
    private readonly AmirFixDbContext _context;
    public RepairDiagnosisRepository(AmirFixDbContext context) => _context = context;
    public Task<RepairDiagnosis?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<RepairDiagnosis>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<RepairDiagnosis>> GetAllAsync(CancellationToken ct = default) => await _context.Set<RepairDiagnosis>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(RepairDiagnosis entity, CancellationToken ct = default) => await _context.Set<RepairDiagnosis>().AddAsync(entity, ct);
    public void Update(RepairDiagnosis entity) => _context.Set<RepairDiagnosis>().Update(entity);
    public void Remove(RepairDiagnosis entity) => _context.Set<RepairDiagnosis>().Remove(entity);
}