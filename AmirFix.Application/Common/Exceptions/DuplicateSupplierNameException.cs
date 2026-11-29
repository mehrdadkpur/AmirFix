namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateSupplierNameException : Exception
{
    public DuplicateSupplierNameException(string name)
        : base($"The Supplier Name '{name}' already exists.")
    {
    }
}