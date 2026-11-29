namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateServiceNameException : Exception
{
    public DuplicateServiceNameException(string name)
        : base($"The Service Name '{name}' already exists.")
    {
    }
}