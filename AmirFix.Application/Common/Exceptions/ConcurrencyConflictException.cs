namespace AmirFix.Application.Common.Exceptions;

public sealed class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException()
        : base("The data was modified by another request. Please retry.")
    {
    }
}