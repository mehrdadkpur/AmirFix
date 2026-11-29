using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class PermissionRepository : IPermissionRepository
{
    private readonly AmirFixDbContext _context;
    public PermissionRepository(AmirFixDbContext context) => _context = context;
    public Task<Permission?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<Permission>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<Permission>> GetAllAsync(CancellationToken ct = default) => await _context.Set<Permission>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Permission entity, CancellationToken ct = default) => await _context.Set<Permission>().AddAsync(entity, ct);
    public void Update(Permission entity) => _context.Set<Permission>().Update(entity);
    public void Remove(Permission entity) => _context.Set<Permission>().Remove(entity);
}