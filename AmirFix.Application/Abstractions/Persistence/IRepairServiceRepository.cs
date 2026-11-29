
using AmirFix.Domain.Entities.Repair;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IRepairServiceRepository
{
    Task<RepairService?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RepairService>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(RepairService entity, CancellationToken cancellationToken = default);
    void Update(RepairService entity);
    void Remove(RepairService entity);
}