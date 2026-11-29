using AmirFix.Domain.Entities.Catalog;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IProductRepository
{
    Task AddAsync(
        Product product,
        CancellationToken cancellationToken);

    Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> GetProductsByBrandAsync(
        Guid brandId,
        CancellationToken cancellationToken);

    Task<Product?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken);

    Task<Product?> GetByCodeAsync(
        string code,
        CancellationToken cancellationToken);

    Task<Product?> GetByBarcodeAsync(
        string barcode,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> GetActiveProductsAsync(
        CancellationToken cancellationToken);

    Task<bool> ExistsProductNameAsync(
        string name,
        CancellationToken cancellationToken);

    Task<bool> ExistsProductCodeAsync(
        string code,
        CancellationToken cancellationToken);

    Task<bool> ExistsProductBarcodeAsync(
        string barcode,
        CancellationToken cancellationToken);
}
