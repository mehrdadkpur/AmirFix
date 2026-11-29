using AmirFix.Application.Features.Users.Common;
using MediatR;

namespace AmirFix.Application.Features.Users.Update;

public sealed record UpdateUserCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string? NationalCode,
    string? HomePhoneNumber,
    string? Email,
    string? Address
) : IRequest<UserDto>;