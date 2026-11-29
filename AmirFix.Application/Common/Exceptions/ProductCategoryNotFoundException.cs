namespace AmirFix.Application.Common.Exceptions;

public sealed class ProductCategoryNotFoundException : Exception
{
    public ProductCategoryNotFoundException(Guid Id)
        : base($"This Product Category {Id} Not Found")
    {
    }
}