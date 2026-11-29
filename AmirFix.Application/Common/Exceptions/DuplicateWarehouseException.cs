namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateWarehouseException : Exception
{
    public DuplicateWarehouseException(string name)
        : base($"The Warehouse With Name '{name}' already exists.")
    {
    }
}