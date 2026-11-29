using AmirFix.Domain.Entities.Inventory;

namespace AmirFix.Application.Common.Interfaces.Repositories;

public interface IStockRepository
{
    Task<Stock?> GetByWarehouseAndProductAsync(
        Guid warehouseId,
        Guid productId,
        CancellationToken cancellationToken);

    Task AddAsync(Stock stock, CancellationToken cancellationToken);

    Task<IReadOnlyList<Stock>> GetAllAsync(CancellationToken cancellationToken);

    Task<Stock?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Stock>> GetReportAsync(
        Guid? warehouseId,
        Guid? productId,
        bool belowMinimumOnly,
        CancellationToken cancellationToken);
}
