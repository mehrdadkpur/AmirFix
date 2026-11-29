using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AmirFixDbContext _context;
    public RefreshTokenRepository(AmirFixDbContext context) => _context = context;
    public Task<RefreshToken?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<RefreshToken>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<RefreshToken>> GetAllAsync(CancellationToken ct = default) => await _context.Set<RefreshToken>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(RefreshToken entity, CancellationToken ct = default) => await _context.Set<RefreshToken>().AddAsync(entity, ct);
    public void Update(RefreshToken entity) => _context.Set<RefreshToken>().Update(entity);
    public void Remove(RefreshToken entity) => _context.Set<RefreshToken>().Remove(entity);
}