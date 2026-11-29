namespace AmirFix.Application.Common.Exceptions;

public sealed class UserNotFoundException : Exception
{
    public UserNotFoundException(Guid Id)
        : base($"This User {Id} Not Found")
    {
    }
}