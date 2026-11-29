namespace AmirFix.Application.Common.Exceptions;

public sealed class ProductNotFoundException : Exception
{
    public ProductNotFoundException(Guid Id)
        : base($"This Product {Id} Not Found")
    {
    }
}