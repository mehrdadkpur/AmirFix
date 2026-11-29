using AmirFix.Application.Features.Users.Common;
using MediatR;

namespace AmirFix.Application.Features.Users.Deactivate;

public sealed record DeactivateUserCommand(Guid Id) : IRequest<UserDto>;