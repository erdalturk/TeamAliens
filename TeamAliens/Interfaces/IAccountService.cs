using TeamAliens.Models;
using TeamAliens.ViewModels;

namespace TeamAliens.Interfaces
{
    public interface IAccountService
    {
        User Login(LoginVM vm);

        string RegisterUser(RegisterVM vm);

        Role PromoteToCaptain(int userId);

        bool DeleteUserAccount(int userId);
    }
}
