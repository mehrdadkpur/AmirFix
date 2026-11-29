using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class ProductBrandRepository : IProductBrandRepository
{
    private readonly AmirFixDbContext _context;
    public ProductBrandRepository(AmirFixDbContext context)
    {
        _context = context;
    }
    public async Task<ProductBrand?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.ProductBrands.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
    public async Task<IReadOnlyList<ProductBrand>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.ProductBrands.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
    }
    public async Task AddAsync(ProductBrand productBrand, CancellationToken cancellationToken)
    {
        await _context.ProductBrands.AddAsync(productBrand, cancellationToken);
    }

    public Task<bool> ExistsBrandNameAsync(string brandName, CancellationToken cancellationToken)
    {
        return _context.ProductBrands.AnyAsync(x => x.Name == brandName, cancellationToken);
    }
}