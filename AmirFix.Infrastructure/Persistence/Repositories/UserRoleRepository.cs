using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class UserRoleRepository : IUserRoleRepository
{
    private readonly AmirFixDbContext _context;
    public UserRoleRepository(AmirFixDbContext context) => _context = context;
    public Task<UserRole?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<UserRole>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<UserRole>> GetAllAsync(CancellationToken ct = default) => await _context.Set<UserRole>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(UserRole entity, CancellationToken ct = default) => await _context.Set<UserRole>().AddAsync(entity, ct);
    public void Update(UserRole entity) => _context.Set<UserRole>().Update(entity);
    public void Remove(UserRole entity) => _context.Set<UserRole>().Remove(entity);
}