using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class IncomeRepository : IIncomeRepository
{
    private readonly AmirFixDbContext _context;
    public IncomeRepository(AmirFixDbContext context) => _context = context;
    public Task<Income?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<Income>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<Income>> GetAllAsync(CancellationToken ct = default) => await _context.Set<Income>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Income entity, CancellationToken ct = default) => await _context.Set<Income>().AddAsync(entity, ct);
    public void Update(Income entity) => _context.Set<Income>().Update(entity);
    public void Remove(Income entity) => _context.Set<Income>().Remove(entity);
}