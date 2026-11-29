namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateProductBrandNameException : Exception
{
    public DuplicateProductBrandNameException(string name)
        : base($"The Brand Name '{name}' already exists.")
    {
    }
}