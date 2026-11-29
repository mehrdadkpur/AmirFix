using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IPaymentMethodRepository
{
    Task<PaymentMethod?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentMethod>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(PaymentMethod entity, CancellationToken cancellationToken = default);
    void Update(PaymentMethod entity);
    void Remove(PaymentMethod entity);
}