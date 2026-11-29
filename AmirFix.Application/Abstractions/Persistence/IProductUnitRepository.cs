using AmirFix.Domain.Entities.Catalog;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IProductUnitRepository
{
    Task AddAsync(ProductUnit productUnit, CancellationToken cancellationToken);
    Task<ProductUnit?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<ProductUnit>> GetAllAsync(CancellationToken cancellationToken);
    Task<bool> ExistsUnitNameAsync(string unitName, CancellationToken cancellationToken);
}