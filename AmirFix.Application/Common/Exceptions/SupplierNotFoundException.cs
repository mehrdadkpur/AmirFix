namespace AmirFix.Application.Common.Exceptions;

public sealed class SupplierNotFoundException : Exception
{
    public SupplierNotFoundException(Guid Id)
        : base($"This Supplier {Id} Not Found")
    {
    }
}