using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Customer;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class CustomerAddressRepository : ICustomerAddressRepository
{
    private readonly AmirFixDbContext _context;
    public CustomerAddressRepository(AmirFixDbContext context)
    {
        _context = context;
    }
    public async Task<CustomerAddress?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {

        return await _context.CustomerAddresss.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
    public async Task<IReadOnlyList<CustomerAddress>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.CustomerAddresss.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
    }
    public async Task AddAsync(CustomerAddress customerAddress, CancellationToken cancellationToken)
    {
        await _context.CustomerAddresss.AddAsync(customerAddress, cancellationToken);
    }
    public async Task<bool> ExistsAddressTitle(string title, CancellationToken cancellationToken)
    {
        return await _context.CustomerAddresss.AnyAsync(x => x.Title == title, cancellationToken);
    }
    public async Task<IReadOnlyList<CustomerAddress>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken)
    {
        return await _context.CustomerAddresss.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
    }

}