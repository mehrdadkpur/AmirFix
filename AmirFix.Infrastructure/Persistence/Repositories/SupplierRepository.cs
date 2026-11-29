using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Supplier;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class SupplierRepository : ISupplierRepository
{
    private readonly AmirFixDbContext _context;
    public SupplierRepository(AmirFixDbContext context) => _context = context;
    public async Task AddAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        await _context.Suppliers.AddAsync(supplier, cancellationToken);
    }
    public async Task<Supplier?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Suppliers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
    public async Task<IReadOnlyList<Supplier>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Suppliers.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsSupplierNameAsync(string name, CancellationToken cancellationToken)
    {
        return await _context.Suppliers.AnyAsync(x => x.Name == name, cancellationToken);
    }
}