using AmirFix.Domain.Entities.Inventory;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IStockAdjustmentRepository
{
    Task<StockAdjustment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StockAdjustment>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(StockAdjustment entity, CancellationToken cancellationToken = default);
    void Update(StockAdjustment entity);
    void Remove(StockAdjustment entity);
}