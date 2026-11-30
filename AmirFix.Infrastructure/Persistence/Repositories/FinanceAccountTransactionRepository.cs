using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;

namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class FinanceAccountTransactionRepository : IFinanceAccountTransactionRepository
{
    private readonly AmirFixDbContext _context;
    public FinanceAccountTransactionRepository(AmirFixDbContext context) => _context = context;

    public async Task<IReadOnlyList<FinanceAccountTransaction>> GetByAccountAsync(Guid accountId, DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var query = _context.Set<FinanceAccountTransaction>().AsNoTracking().Where(x => x.FinanceAccountId == accountId);
        if (fromDate.HasValue) query = query.Where(x => x.TransactionDate >= fromDate.Value.Date);
        if (toDate.HasValue) query = query.Where(x => x.TransactionDate < toDate.Value.Date.AddDays(1));
        return await query.OrderBy(x => x.TransactionDate).ThenBy(x => x.CreatedAt).ToListAsync(ct);
    }

    public async Task AddAsync(FinanceAccountTransaction entity, CancellationToken ct = default)
        => await _context.Set<FinanceAccountTransaction>().AddAsync(entity, ct);
}
