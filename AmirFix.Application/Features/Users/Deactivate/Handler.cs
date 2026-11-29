using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Users.Common;
using MediatR;

namespace AmirFix.Application.Features.Users.Deactivate;

public sealed class DeactivateUserHandler : IRequestHandler<DeactivateUserCommand, UserDto>
{
    private readonly IUserRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateUserHandler(IUserRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (user is null)
            throw new UserNotFoundException(request.Id);

        if (user.IsActive)
        {
            user.Deactivate();

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return user.ToDto();
    }
}