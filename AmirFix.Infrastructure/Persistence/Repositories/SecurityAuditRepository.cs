using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class SecurityAuditRepository : ISecurityAuditRepository
{
    private readonly AmirFixDbContext _context;
    public SecurityAuditRepository(AmirFixDbContext context) => _context = context;
    public Task<SecurityAudit?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<SecurityAudit>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<SecurityAudit>> GetAllAsync(CancellationToken ct = default) => await _context.Set<SecurityAudit>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(SecurityAudit entity, CancellationToken ct = default) => await _context.Set<SecurityAudit>().AddAsync(entity, ct);
    public void Update(SecurityAudit entity) => _context.Set<SecurityAudit>().Update(entity);
    public void Remove(SecurityAudit entity) => _context.Set<SecurityAudit>().Remove(entity);
}