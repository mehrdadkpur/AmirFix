using AmirFix.Domain.Entities.Repair;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IRepairDeviceRepository
{
    Task<RepairDevice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RepairDevice>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(RepairDevice entity, CancellationToken cancellationToken = default);
    void Update(RepairDevice entity);
    void Remove(RepairDevice entity);
}