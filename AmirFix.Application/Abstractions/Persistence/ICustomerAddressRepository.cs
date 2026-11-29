using AmirFix.Domain.Entities.Customer;
namespace AmirFix.Application.Abstractions.Persistence;

public interface ICustomerAddressRepository
{
    Task<CustomerAddress?> GetByIdAsync(Guid id, CancellationToken cancellationToken );
    Task<IReadOnlyList<CustomerAddress>> GetAllAsync(CancellationToken cancellationToken);
    Task AddAsync(CustomerAddress entity, CancellationToken cancellationToken);
    Task<bool> ExistsAddressTitle(string title, CancellationToken cancellationToken);
    Task<IReadOnlyList<CustomerAddress>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
}