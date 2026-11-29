using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Users.Common;
using AmirFix.Application.Features.Users.GetById;
using AmirFix.Application.Common.Exceptions;
using MediatR;

public sealed class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly IUserRepository _repository;

    public GetUserByIdHandler(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync( request.Id,cancellationToken);

        if (user is null)
            throw new UserNotFoundException(request.Id);

        return user.ToDto();
    }
}