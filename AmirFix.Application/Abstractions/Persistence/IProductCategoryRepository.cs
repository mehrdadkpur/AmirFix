
using AmirFix.Domain.Entities.Catalog;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IProductCategoryRepository
{
    Task AddAsync(ProductCategory productCategory, CancellationToken cancellationToken);
    Task<ProductCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<ProductCategory>> GetAllAsync(CancellationToken cancellationToken);
    Task<bool> ExistsCategoryNameAsync(string categoryName, CancellationToken cancellationToken);

}