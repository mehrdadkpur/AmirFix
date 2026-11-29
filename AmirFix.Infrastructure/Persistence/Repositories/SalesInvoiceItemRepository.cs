using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class SalesInvoiceItemRepository : ISalesInvoiceItemRepository
{
    private readonly AmirFixDbContext _context;
    public SalesInvoiceItemRepository(AmirFixDbContext context) => _context = context;
    public Task<SalesInvoiceItem?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<SalesInvoiceItem>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<SalesInvoiceItem>> GetAllAsync(CancellationToken ct = default) => await _context.Set<SalesInvoiceItem>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(SalesInvoiceItem entity, CancellationToken ct = default) => await _context.Set<SalesInvoiceItem>().AddAsync(entity, ct);
    public void Update(SalesInvoiceItem entity) => _context.Set<SalesInvoiceItem>().Update(entity);
    public void Remove(SalesInvoiceItem entity) => _context.Set<SalesInvoiceItem>().Remove(entity);
}