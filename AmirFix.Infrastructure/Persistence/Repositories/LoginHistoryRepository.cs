using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class LoginHistoryRepository : ILoginHistoryRepository
{
    private readonly AmirFixDbContext _context;
    public LoginHistoryRepository(AmirFixDbContext context) => _context = context;
    public Task<LoginHistory?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<LoginHistory>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<LoginHistory>> GetAllAsync(CancellationToken ct = default) => await _context.Set<LoginHistory>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(LoginHistory entity, CancellationToken ct = default) => await _context.Set<LoginHistory>().AddAsync(entity, ct);
    public void Update(LoginHistory entity) => _context.Set<LoginHistory>().Update(entity);
    public void Remove(LoginHistory entity) => _context.Set<LoginHistory>().Remove(entity);
}