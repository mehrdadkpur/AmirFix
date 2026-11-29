using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class PaymentRepository : IPaymentRepository
{
    private readonly AmirFixDbContext _context;
    public PaymentRepository(AmirFixDbContext context) => _context = context;
    public Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<Payment>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<Payment>> GetAllAsync(CancellationToken ct = default) => await _context.Set<Payment>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Payment entity, CancellationToken ct = default) => await _context.Set<Payment>().AddAsync(entity, ct);
    public void Update(Payment entity) => _context.Set<Payment>().Update(entity);
    public void Remove(Payment entity) => _context.Set<Payment>().Remove(entity);
}