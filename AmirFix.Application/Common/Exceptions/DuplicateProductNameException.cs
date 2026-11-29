namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateProductNameException : Exception
{
    public DuplicateProductNameException(string name)
        : base($"The Product Name '{name}' already exists.")
    {
    }
}