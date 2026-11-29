namespace AmirFix.Application.Common.Exceptions;

public sealed class CustomerAddressNotFoundException : Exception
{
    public CustomerAddressNotFoundException(Guid Id)
        : base($"This Address {Id} Not Found")
    {
    }
}