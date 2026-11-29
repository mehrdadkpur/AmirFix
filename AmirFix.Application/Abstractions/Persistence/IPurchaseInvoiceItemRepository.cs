using AmirFix.Domain.Entities.Purchase;
namespace AmirFix.Application.Abstractions.Persistence;

public interface IPurchaseInvoiceItemRepository
{
    Task<PurchaseInvoiceItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PurchaseInvoiceItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PurchaseInvoiceItem>> GetByInvoiceIdAsync(Guid invoiceId, CancellationToken cancellationToken = default);
    Task AddAsync(PurchaseInvoiceItem entity, CancellationToken cancellationToken = default);
    void Update(PurchaseInvoiceItem entity);
    void Remove(PurchaseInvoiceItem entity);
}