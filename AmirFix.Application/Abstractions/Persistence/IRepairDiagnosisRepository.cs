using AmirFix.Domain.Entities.Repair;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IRepairDiagnosisRepository
{
    Task<RepairDiagnosis?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RepairDiagnosis>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(RepairDiagnosis entity, CancellationToken cancellationToken = default);
    void Update(RepairDiagnosis entity);
    void Remove(RepairDiagnosis entity);
}