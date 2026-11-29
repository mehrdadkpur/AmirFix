using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;

namespace AmirFix.Infrastructure.Persistence.Repositories;

public sealed class WarehouseRepository : IWarehouseRepository
{
    private readonly AmirFixDbContext _context;
    public WarehouseRepository(AmirFixDbContext context) 
    { 
        _context = context; 
    }
    public async Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        await _context.Warehouses.AddAsync(warehouse, cancellationToken);
    }
    public async Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Warehouses.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
    public async Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Warehouses.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsWarehouseNameAsync(string name, CancellationToken cancellationToken)
    {
        return await _context.Warehouses.AnyAsync(x => x.Name == name, cancellationToken);
    }

}