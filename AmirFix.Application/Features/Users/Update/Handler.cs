using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Users.Common;
using AmirFix.Application.Common.Exceptions;
using MediatR;

namespace AmirFix.Application.Features.Users.Update;

public sealed class UpdateUserHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IUserRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserHandler(IUserRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync( request.Id, cancellationToken);
            if (user is null)
            {
                throw new UserNotFoundException(request.Id);
            }

        user.Update(
            request.FirstName,
            request.LastName,
            request.NationalCode,
            request.HomePhoneNumber,
            request.Email,
            request.Address);


        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.ToDto();
    }
}