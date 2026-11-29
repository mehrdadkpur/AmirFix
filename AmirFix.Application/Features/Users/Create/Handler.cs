using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Users.Common;
using AmirFix.Application.Features.Users.Create;
using AmirFix.Domain.Entities.Identity;
using MediatR;

namespace AmirFix.Application.Features.Branches.Create
{
    public sealed class CreateUserHandler : IRequestHandler<CreateUserCommand , UserDto>
    {
        private readonly IUserRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _repository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDto> Handle(CreateUserCommand request , CancellationToken cancellationToken)
        {
            var existsMobile = await _repository.ExistsByPhoneNumberAsync(request.PhoneNumber , cancellationToken);

            if (existsMobile)
            {
                throw new DuplicatePhoneNumberException(request.PhoneNumber);
            }


            var user = User.Create(request.PhoneNumber, request.PasswordHash, request.FirstName, request.LastName , request.NationalCode,request.HomePhoneNumber, request.Email , request.Address);

            await _repository.AddAsync(user, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user.ToDto();
        }
    }
}
