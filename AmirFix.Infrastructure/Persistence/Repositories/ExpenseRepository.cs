using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class ExpenseRepository : IExpenseRepository
{
    private readonly AmirFixDbContext _context;
    public ExpenseRepository(AmirFixDbContext context) => _context = context;
    public Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<Expense>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<Expense>> GetAllAsync(CancellationToken ct = default) => await _context.Set<Expense>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Expense entity, CancellationToken ct = default) => await _context.Set<Expense>().AddAsync(entity, ct);
    public void Update(Expense entity) => _context.Set<Expense>().Update(entity);
    public void Remove(Expense entity) => _context.Set<Expense>().Remove(entity);
}