using AmirFix.Application.Features.Users.Common;
using MediatR;

namespace AmirFix.Application.Features.Users.Create
{
    public sealed record CreateUserCommand(
        string PhoneNumber,
        string PasswordHash,
        string FirstName,
        string LastName,
        string? NationalCode,
        string? HomePhoneNumber,
        string? Email,
        string? Address
        ) :IRequest<UserDto>;
}
