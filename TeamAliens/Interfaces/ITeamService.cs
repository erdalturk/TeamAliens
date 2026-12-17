using TeamAliens.Data;
using TeamAliens.Models;
using TeamAliens.ViewModels;

namespace TeamAliens.Interfaces
{
    public interface ITeamService
    {
        bool CreateTeam(TeamCreateVM vm, int userId);

        List<Astronaut> GetAvailableAstronauts(
            string searchName = null, string filterProfession = "All", int? minScore = null, int? maxScore = null);

        // Kaptan seçtiği astronotu takıma dahil eder
        bool AddAstronautToTeam(int astronautId, int teamId);

        // Kaptan astronotu takımdan çıkarır (TeamId'yi tekrar null yapar)
        bool RemoveAstronautFromTeam(int astronautId);
        
        List<TeamGalleryVM> GetTeamsForGallery();

        // Kaptanın takımları filtre boş olursa hepsi gelir
        List<Team> GetMyFleet(int userId, string filterStatus = "All", string searchName = null);

        // Bir takımı sildiğimizde onun bağlantılarını da siler ama astronot nesnesi silinmez
        bool DeleteTeam(int teamId);

        Team GetTeamDetails(int teamId);
    }
}
