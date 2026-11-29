
using AmirFix.Domain.Entities.Purchase;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IPurchaseInvoiceRepository
{
    Task<PurchaseInvoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PurchaseInvoice>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(PurchaseInvoice entity, CancellationToken cancellationToken = default);
    void Update(PurchaseInvoice entity);
    void Remove(PurchaseInvoice entity);
}