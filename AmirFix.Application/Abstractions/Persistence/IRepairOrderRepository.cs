using AmirFix.Domain.Entities.Repair;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IRepairOrderRepository
{
    Task<RepairOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RepairOrder>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(RepairOrder entity, CancellationToken cancellationToken = default);
    void Update(RepairOrder entity);
    void Remove(RepairOrder entity);
}