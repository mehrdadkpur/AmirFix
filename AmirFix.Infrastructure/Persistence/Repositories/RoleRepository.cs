using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class RoleRepository : IRoleRepository
{
    private readonly AmirFixDbContext _context;
    public RoleRepository(AmirFixDbContext context) => _context = context;
    public Task<Role?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<Role>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken ct = default) => await _context.Set<Role>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Role entity, CancellationToken ct = default) => await _context.Set<Role>().AddAsync(entity, ct);
    public void Update(Role entity) => _context.Set<Role>().Update(entity);
    public void Remove(Role entity) => _context.Set<Role>().Remove(entity);
}