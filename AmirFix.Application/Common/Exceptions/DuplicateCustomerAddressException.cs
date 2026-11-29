namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateCustomerAddressException : Exception
{
    public DuplicateCustomerAddressException(string title)
        : base($"The Address With Title '{title}' already exists.")
    {
    }
}