using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Customer;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly AmirFixDbContext _context;
    public CustomerRepository(AmirFixDbContext context) => _context = context;
    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default) => _context.Set<Customer>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken ct = default) => await _context.Set<Customer>().AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Customer entity, CancellationToken ct = default) => await _context.Set<Customer>().AddAsync(entity, ct);
    public void Update(Customer entity) => _context.Set<Customer>().Update(entity);
    public void Remove(Customer entity) => _context.Set<Customer>().Remove(entity);
}