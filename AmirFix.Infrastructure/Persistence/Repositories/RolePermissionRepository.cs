
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class RolePermissionRepository : IRolePermissionRepository
{
    private readonly AmirFixDbContext _context;
    public RolePermissionRepository(AmirFixDbContext context) => _context = context;
    public Task<RolePermission?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<RolePermission>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<RolePermission>> GetAllAsync(CancellationToken ct = default) => await _context.Set<RolePermission>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(RolePermission entity, CancellationToken ct = default) => await _context.Set<RolePermission>().AddAsync(entity, ct);
    public void Update(RolePermission entity) => _context.Set<RolePermission>().Update(entity);
    public void Remove(RolePermission entity) => _context.Set<RolePermission>().Remove(entity);
}