using AmirFix.Domain.Entities.Catalog;
using AmirFix.Domain.Entities.Supplier;
namespace AmirFix.Application.Abstractions.Persistence;

public interface ISupplierRepository
{
    Task AddAsync(Supplier supplier, CancellationToken cancellationToken);
    Task<Supplier?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Supplier>> GetAllAsync(CancellationToken cancellationToken);
    Task<bool> ExistsSupplierNameAsync(string name, CancellationToken cancellationToken);
}
