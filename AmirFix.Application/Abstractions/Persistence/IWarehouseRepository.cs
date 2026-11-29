
using AmirFix.Domain.Entities.Inventory;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IWarehouseRepository
{
    Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken);
    Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken cancellationToken);
    Task<bool> ExistsWarehouseNameAsync(string name, CancellationToken cancellationToken);
}