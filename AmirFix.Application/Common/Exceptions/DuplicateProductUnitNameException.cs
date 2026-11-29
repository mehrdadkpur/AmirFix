namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateProductUnitNameException : Exception
{
    public DuplicateProductUnitNameException(string name)
        : base($"The Unit Name '{name}' already exists.")
    {
    }
}