namespace AmirFix.Application.Common.Exceptions;

public sealed class CustomerNotFoundException : Exception
{
    public CustomerNotFoundException(Guid Id)
        : base($"This Customer {Id} Not Found")
    {
    }
}