using AmirFix.Domain.Entities.Repair;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IRepairPartRepository
{
    Task<RepairPart?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RepairPart>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(RepairPart entity, CancellationToken cancellationToken = default);
    void Update(RepairPart entity);
    void Remove(RepairPart entity);
}