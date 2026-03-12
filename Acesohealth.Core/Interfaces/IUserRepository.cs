using Acesohealth.Core.Features.Commands.User;
using Acesohealth.Core.Features.DTO;

namespace Acesohealth.Core.Interfaces
{
    public interface IUserRepository
    {
        Task<Users> CheckUserLoginCredentialAsync(string userName, string password);

        Task<int> CreateUserAsync(CreateUserCommand model, string passwordHash);

        Task<object> GetUserTypeAsync();

        //Task<object> ActivateUserAsync(int userId);

        //Task<int> ForgotPasswordAsync(string email);

        //Task<Users> GetUserDetailByIdAsync(int userId);

        //Task<int> SetNewPasswordAsync(int userId, string password);

        //Task<object> GetCountryListAsync();

        //Task<object> GetStateListAsync();

    }
}
