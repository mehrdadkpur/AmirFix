namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateProductCodeException : Exception
{
    public DuplicateProductCodeException(string code)
        : base($"The Product Code '{code}' already exists.")
    {
    }
}