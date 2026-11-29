using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class PayableRepository : IPayableRepository
{
    private readonly AmirFixDbContext _context;
    public PayableRepository(AmirFixDbContext context) => _context = context;
    public Task<Payable?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<Payable>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<Payable>> GetAllAsync(CancellationToken ct = default) => await _context.Set<Payable>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Payable entity, CancellationToken ct = default) => await _context.Set<Payable>().AddAsync(entity, ct);
    public void Update(Payable entity) => _context.Set<Payable>().Update(entity);
    public void Remove(Payable entity) => _context.Set<Payable>().Remove(entity);
}