
namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateStockException : Exception
{
    public DuplicateStockException()
        : base("Stock for this product already exists in the warehouse.")
    {
    }
}