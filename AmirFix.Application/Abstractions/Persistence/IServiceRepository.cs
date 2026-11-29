
using AmirFix.Domain.Entities.Catalog;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IServiceRepository
{
    Task AddAsync(Service entity, CancellationToken cancellationToken);
    Task<Service?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Service>> GetAllAsync(CancellationToken cancellationToken);
    Task<bool> ExistsServiceNameAsync(string name, CancellationToken cancellationToken);
}