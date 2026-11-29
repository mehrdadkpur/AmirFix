using AmirFix.Domain.Entities.Identity;

namespace AmirFix.Application.Features.Users.Common
{
    public static class UserMapper
    {
        public static UserDto ToDto(this User branch)
        {
            return new UserDto(
                branch.Id, 
                branch.PhoneNumber,
                branch.PasswordHash,
                branch.FirstName,
                branch.LastName,
                branch.NationalCode,
                branch.HomePhoneNumber,
                branch.Email,
                branch.Address, 
                branch.IsActive);
        }
    }
}
