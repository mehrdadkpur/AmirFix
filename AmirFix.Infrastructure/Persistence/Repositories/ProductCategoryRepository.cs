using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class ProductCategoryRepository : IProductCategoryRepository
{
    private readonly AmirFixDbContext _context;
    public ProductCategoryRepository(AmirFixDbContext context) 
    { 
        _context = context; 
    }
    public async Task<ProductCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.ProductCategories.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
    public async Task<IReadOnlyList<ProductCategory>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.ProductCategories.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
    }
    public async Task AddAsync(ProductCategory productCategory, CancellationToken cancellationToken)
    {
        await _context.ProductCategories.AddAsync(productCategory, cancellationToken);
    }

    public Task<bool> ExistsCategoryNameAsync(string categoryName, CancellationToken cancellationToken)
    {
        return _context.ProductCategories.AnyAsync(x => x.Name == categoryName, cancellationToken);
    }
}