using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class ProductUnitRepository : IProductUnitRepository
{
    private readonly AmirFixDbContext _context;
    public ProductUnitRepository(AmirFixDbContext context) 
    { 
        _context = context; 
    }

    public async Task<ProductUnit?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.ProductUnits.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
    public async Task<IReadOnlyList<ProductUnit>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.ProductUnits.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
    }
    public async Task AddAsync(ProductUnit productUnit, CancellationToken cancellationToken)
    {
        await _context.ProductUnits.AddAsync(productUnit, cancellationToken);
    }

    public Task<bool> ExistsUnitNameAsync(string unitName, CancellationToken cancellationToken)
    {
        return _context.ProductUnits.AnyAsync(x => x.Name == unitName, cancellationToken);
    }
}