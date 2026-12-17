using TeamAliens.ViewModels;
using static TeamAliens.ViewModels.SpaceAcademyVM;

namespace TeamAliens.Interfaces
{
    public interface ISpaceAcademyService
    {
     
        int CalculateAstronautScore(SpaceAcademyVM.AbilityTestVM vm, int userId);

     
        string PromoteCaptain(SpaceAcademyVM.RankTestVM vm, int userId);
    }
}
