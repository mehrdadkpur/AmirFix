using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AmirFix.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private const string StockUniqueIndex =
        "IX_Stocks_WarehouseId_ProductId";

    private readonly AmirFixDbContext _context;

    public UnitOfWork(AmirFixDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrencyConflictException();
        }
        catch (DbUpdateException ex)
            when (IsStockUniqueConstraintViolation(ex))
        {
            throw new DuplicateStockException();
        }
    }

    private static bool IsStockUniqueConstraintViolation(
        DbUpdateException exception)
    {
        for (Exception? current = exception;
             current is not null;
             current = current.InnerException)
        {
            if (current is SqlException sqlException &&
                (sqlException.Number == 2601 ||
                 sqlException.Number == 2627) &&
                sqlException.Message.Contains(
                    StockUniqueIndex,
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}