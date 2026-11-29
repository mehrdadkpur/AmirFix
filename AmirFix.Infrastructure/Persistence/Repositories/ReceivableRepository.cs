using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class ReceivableRepository : IReceivableRepository
{
    private readonly AmirFixDbContext _context;
    public ReceivableRepository(AmirFixDbContext context) => _context = context;
    public Task<Receivable?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<Receivable>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<Receivable>> GetAllAsync(CancellationToken ct = default) => await _context.Set<Receivable>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Receivable entity, CancellationToken ct = default) => await _context.Set<Receivable>().AddAsync(entity, ct);
    public void Update(Receivable entity) => _context.Set<Receivable>().Update(entity);
    public void Remove(Receivable entity) => _context.Set<Receivable>().Remove(entity);
}