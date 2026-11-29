using AmirFix.Application.Features.Users.Common;
using MediatR;

namespace AmirFix.Application.Features.Users.GetById;

public sealed record GetUserByIdQuery(Guid Id) : IRequest<UserDto>;