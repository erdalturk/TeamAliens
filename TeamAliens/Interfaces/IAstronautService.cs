using Microsoft.AspNetCore.Mvc.Rendering;
using TeamAliens.Models;
using TeamAliens.ViewModels;

namespace TeamAliens.Interfaces
{
    public interface IAstronautService
    {
        //kayıt olurken meslek seçiminde dropdown olsun diye
        List<SelectListItem> ListProfessions();

        void AddAstronaut(AstronautVM vm);

        AstronautProfileVM GetAstronautProfile(int userId);

        Astronaut GetAstronautByUserId(int userId);
        bool UpdateAstronaut(AstronautEditVM vm);
    }
}
