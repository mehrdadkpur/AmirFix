using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class ServiceRepository : IServiceRepository
{
    private readonly AmirFixDbContext _context;
    public ServiceRepository(AmirFixDbContext context) 
    { 
        _context = context;
    }

    public async Task AddAsync(Service service, CancellationToken cancellationToken) 
    { 
        await _context.Services.AddAsync(service, cancellationToken); 
    }
    public async Task<Service?> GetByIdAsync(Guid id, CancellationToken cancellationToken) 
    { 
        return await _context.Services.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
    public async Task<IReadOnlyList<Service>> GetAllAsync(CancellationToken cancellationToken) 
    { 
        return await _context.Services.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken); 
    }

    public async Task<bool> ExistsServiceNameAsync(string name, CancellationToken cancellationToken)
    {
        return await _context.Services.AnyAsync(x => x.Name == name, cancellationToken);
    }
}