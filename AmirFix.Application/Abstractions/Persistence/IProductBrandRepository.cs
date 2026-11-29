
using AmirFix.Domain.Entities.Catalog;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IProductBrandRepository
{
    Task<ProductBrand?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<ProductBrand>> GetAllAsync(CancellationToken cancellationToken);
    Task AddAsync(ProductBrand productBrand, CancellationToken cancellationToken);
    Task<bool> ExistsBrandNameAsync(string brandName, CancellationToken cancellationToken);
}