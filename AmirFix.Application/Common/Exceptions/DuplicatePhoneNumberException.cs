namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicatePhoneNumberException : Exception
{
    public DuplicatePhoneNumberException(string phoneNumber)
        : base($"The User With Phone Nomber '{phoneNumber}' already exists.")
    {
    }
}