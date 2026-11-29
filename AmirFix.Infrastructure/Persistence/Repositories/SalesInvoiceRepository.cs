using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class SalesInvoiceRepository : ISalesInvoiceRepository
{
    private readonly AmirFixDbContext _context;
    public SalesInvoiceRepository(AmirFixDbContext context) => _context = context;
    public Task<SalesInvoice?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<SalesInvoice>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<SalesInvoice>> GetAllAsync(CancellationToken ct = default) => await _context.Set<SalesInvoice>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(SalesInvoice entity, CancellationToken ct = default) => await _context.Set<SalesInvoice>().AddAsync(entity, ct);
    public void Update(SalesInvoice entity) => _context.Set<SalesInvoice>().Update(entity);
    public void Remove(SalesInvoice entity) => _context.Set<SalesInvoice>().Remove(entity);
}