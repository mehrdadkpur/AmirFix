using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class PaymentMethodRepository : IPaymentMethodRepository
{
    private readonly AmirFixDbContext _context;
    public PaymentMethodRepository(AmirFixDbContext context) => _context = context;
    public Task<PaymentMethod?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<PaymentMethod>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<PaymentMethod>> GetAllAsync(CancellationToken ct = default) => await _context.Set<PaymentMethod>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(PaymentMethod entity, CancellationToken ct = default) => await _context.Set<PaymentMethod>().AddAsync(entity, ct);
    public void Update(PaymentMethod entity) => _context.Set<PaymentMethod>().Update(entity);
    public void Remove(PaymentMethod entity) => _context.Set<PaymentMethod>().Remove(entity);
}