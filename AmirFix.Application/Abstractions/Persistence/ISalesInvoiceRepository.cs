
using AmirFix.Domain.Entities.Sales;
namespace AmirFix.Application.Abstractions.Persistence;

public interface ISalesInvoiceRepository
{
    Task<SalesInvoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SalesInvoice>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(SalesInvoice entity, CancellationToken cancellationToken = default);
    void Update(SalesInvoice entity);
    void Remove(SalesInvoice entity);
}
