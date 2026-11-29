using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Users.Common;

using MediatR;

namespace AmirFix.Application.Features.Users.Create;

public sealed class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, IReadOnlyList<UserDto>>
{
    private readonly IUserRepository _repository;

    public GetAllUsersHandler(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<UserDto>> Handle(GetAllUsersQuery request,CancellationToken cancellationToken)
    {
        var users = await _repository.GetAllAsync(cancellationToken);

        return users.Select(x => x.ToDto()).ToList();
    }
}