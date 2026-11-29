using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Purchase;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class PurchaseInvoiceItemRepository : IPurchaseInvoiceItemRepository
{
    private readonly AmirFixDbContext _context;
    public PurchaseInvoiceItemRepository(AmirFixDbContext context) => _context = context;
    public Task<PurchaseInvoiceItem?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<PurchaseInvoiceItem>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<PurchaseInvoiceItem>> GetAllAsync(CancellationToken ct = default) => await _context.Set<PurchaseInvoiceItem>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task<IReadOnlyList<PurchaseInvoiceItem>> GetByInvoiceIdAsync(Guid invoiceId, CancellationToken ct = default) => await _context.Set<PurchaseInvoiceItem>().AsNoTracking().Where(x => x.PurchaseInvoiceId == invoiceId).OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(PurchaseInvoiceItem entity, CancellationToken ct = default) => await _context.Set<PurchaseInvoiceItem>().AddAsync(entity, ct);
    public void Update(PurchaseInvoiceItem entity) => _context.Set<PurchaseInvoiceItem>().Update(entity);
    public void Remove(PurchaseInvoiceItem entity) => _context.Set<PurchaseInvoiceItem>().Remove(entity);
}