namespace AmirFix.Application.Common.Exceptions;

public sealed class UniqueConstraintViolationException : Exception
{
    public UniqueConstraintViolationException()
        : base("A unique constraint was violated.")
    {
    }
}