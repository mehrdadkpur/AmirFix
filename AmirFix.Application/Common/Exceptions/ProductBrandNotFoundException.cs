namespace AmirFix.Application.Common.Exceptions;

public sealed class ProductBrandNotFoundException : Exception
{
    public ProductBrandNotFoundException(Guid Id)
        : base($"This Product Brand {Id} Not Found")
    {
    }
}