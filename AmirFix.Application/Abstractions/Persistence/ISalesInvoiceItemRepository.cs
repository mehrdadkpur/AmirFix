using AmirFix.Domain.Entities.Sales;
namespace AmirFix.Application.Abstractions.Persistence;

public interface ISalesInvoiceItemRepository
{
    Task<SalesInvoiceItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SalesInvoiceItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(SalesInvoiceItem entity, CancellationToken cancellationToken = default);
    void Update(SalesInvoiceItem entity);
    void Remove(SalesInvoiceItem entity);
}