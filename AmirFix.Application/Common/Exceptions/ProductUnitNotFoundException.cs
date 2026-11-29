namespace AmirFix.Application.Common.Exceptions;

public sealed class ProductUnitNotFoundException : Exception
{
    public ProductUnitNotFoundException(Guid Id)
        : base($"This Product Unit {Id} Not Found")
    {
    }
}