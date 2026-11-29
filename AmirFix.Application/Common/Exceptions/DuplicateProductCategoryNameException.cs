namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateProductCategoryNameException : Exception
{
    public DuplicateProductCategoryNameException(string name)
        : base($"The Category Name '{name}' already exists.")
    {
    }
}