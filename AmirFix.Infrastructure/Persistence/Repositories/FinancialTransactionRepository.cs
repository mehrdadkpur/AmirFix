using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class FinancialTransactionRepository : IFinancialTransactionRepository
{
    private readonly AmirFixDbContext _context;
    public FinancialTransactionRepository(AmirFixDbContext context) => _context = context;
    public Task<FinancialTransaction?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<FinancialTransaction>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<FinancialTransaction>> GetAllAsync(CancellationToken ct = default) => await _context.Set<FinancialTransaction>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(FinancialTransaction entity, CancellationToken ct = default) => await _context.Set<FinancialTransaction>().AddAsync(entity, ct);
    public void Update(FinancialTransaction entity) => _context.Set<FinancialTransaction>().Update(entity);
    public void Remove(FinancialTransaction entity) => _context.Set<FinancialTransaction>().Remove(entity);
}