namespace AmirFix.Application.Features.Users.Common
{
    public sealed record UserDto(
        Guid Id,
        string PhoneNumber,
        string PasswordHash,
        string FirstName,
        string LastName,
        string? NationalCode,
        string? HomePhoneNumber,
        string? Email,
        string? Address,
        bool IsActive
        );
}

