using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Purchase;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class PurchaseInvoiceRepository : IPurchaseInvoiceRepository
{
    private readonly AmirFixDbContext _context;
    public PurchaseInvoiceRepository(AmirFixDbContext context) => _context = context;
    public Task<PurchaseInvoice?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<PurchaseInvoice>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<PurchaseInvoice>> GetAllAsync(CancellationToken ct = default) => await _context.Set<PurchaseInvoice>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(PurchaseInvoice entity, CancellationToken ct = default) => await _context.Set<PurchaseInvoice>().AddAsync(entity, ct);
    public void Update(PurchaseInvoice entity) => _context.Set<PurchaseInvoice>().Update(entity);
    public void Remove(PurchaseInvoice entity) => _context.Set<PurchaseInvoice>().Remove(entity);
}