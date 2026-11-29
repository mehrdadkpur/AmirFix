namespace AmirFix.Application.Common.Exceptions;

public sealed class ServiceNotFoundException : Exception
{
    public ServiceNotFoundException(Guid Id)
        : base($"This Service {Id} Not Found")
    {
    }
}