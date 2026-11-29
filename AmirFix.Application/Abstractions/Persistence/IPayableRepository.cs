using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IPayableRepository
{
    Task<Payable?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Payable>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Payable entity, CancellationToken cancellationToken = default);
    void Update(Payable entity);
    void Remove(Payable entity);
}