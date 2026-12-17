using TeamAliens.Models;
using TeamAliens.ViewModels;

namespace TeamAliens.Interfaces
{
    public interface ICaptainService
    {
        void AddCaptain(CaptainVM vm);
        bool PromoteToCaptain(int userId);

        //edit için
        Captain GetCaptainByUserId(int userId);

        bool UpdateCaptain(CaptainEditVM vm);
    }
}
