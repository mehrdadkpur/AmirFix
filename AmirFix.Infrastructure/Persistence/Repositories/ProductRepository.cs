
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Catalog;
using AmirFix.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AmirFix.Infrastructure.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly AmirFixDbContext _context;

    public ProductRepository(AmirFixDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        Product product,
        CancellationToken cancellationToken)
    {
        await _context.Products.AddAsync(product, cancellationToken);
    }

    public async Task<Product?> GetByIdAsync( Guid id, CancellationToken cancellationToken)
    {
        return await _context.Products.FirstOrDefaultAsync( x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync( CancellationToken cancellationToken)
    {
        return await _context.Products.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetProductsByBrandAsync( Guid brandId, CancellationToken cancellationToken)
    {
        return await _context.Products.AsNoTracking() .Where(x => x.ProductBrandId == brandId).ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByNameAsync( string name, CancellationToken cancellationToken)
    {
        name = name.Trim();

        return await _context.Products.AsNoTracking().FirstOrDefaultAsync( x => x.Name == name,cancellationToken);
    }

    public async Task<Product?> GetByCodeAsync(string code,CancellationToken cancellationToken)
    {
        code = code.Trim();

        return await _context.Products.AsNoTracking().FirstOrDefaultAsync(
                x => x.Code == code, cancellationToken);
    }

    public async Task<Product?> GetByBarcodeAsync( string barcode, CancellationToken cancellationToken)
    {
        barcode = barcode.Trim();

        return await _context.Products.AsNoTracking().FirstOrDefaultAsync( x => x.Barcode == barcode, cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetActiveProductsAsync( CancellationToken cancellationToken)
    {
        return await _context.Products.AsNoTracking().Where(x => x.IsActive).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsProductNameAsync(string name, CancellationToken cancellationToken)
    {
        name = name.Trim();

        return await _context.Products.AnyAsync(x => x.Name == name,cancellationToken);
    }

    public async Task<bool> ExistsProductCodeAsync(string code,CancellationToken cancellationToken)
    {
        code = code.Trim();

        return await _context.Products.AnyAsync(x => x.Code == code,cancellationToken);
    }

    public async Task<bool> ExistsProductBarcodeAsync( string barcode, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return false;

        barcode = barcode.Trim();

        return await _context.Products.AnyAsync( x => x.Barcode == barcode, cancellationToken);
    }
}
