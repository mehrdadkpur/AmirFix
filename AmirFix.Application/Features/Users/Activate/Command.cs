using AmirFix.Application.Features.Users.Common;
using MediatR;

namespace AmirFix.Application.Features.Users.Activate;

public sealed record ActivateUserCommand(Guid Id) : IRequest<UserDto>;