using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;

namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class FinanceAccountRepository : IFinanceAccountRepository
{
    private readonly AmirFixDbContext _context;
    public FinanceAccountRepository(AmirFixDbContext context) => _context = context;
    public Task<FinanceAccount?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<FinanceAccount>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<FinanceAccount>> GetAllAsync(CancellationToken ct = default) => await _context.Set<FinanceAccount>().AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct);
    public async Task AddAsync(FinanceAccount entity, CancellationToken ct = default) => await _context.Set<FinanceAccount>().AddAsync(entity, ct);
    public void Update(FinanceAccount entity) => _context.Set<FinanceAccount>().Update(entity);
}
