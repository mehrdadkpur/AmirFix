using AmirFix.Application.Features.Users.Common;
using MediatR;

namespace AmirFix.Application.Features.Users.Create;

    public sealed record GetAllUsersQuery : IRequest<IReadOnlyList<UserDto>>;