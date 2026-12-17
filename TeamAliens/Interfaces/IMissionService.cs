using TeamAliens.Models;

namespace TeamAliens.Interfaces
{
    public interface IMissionService
    {
        //görevi olmayan takımlar
        List<Team> GetIdleTeams(int userId);

        // Takıma görev atama
        bool AssignMission(int teamId, int missionId);

        // Görevi tamamlar ve sonucu (hikayeyi) döner
        string CompleteMission(int teamId);

        void CreateMission(Mission mission);

        //parametreler null olduğunu tümünü getirir
        List<Mission> GetAllMissions(string searchName = null, string filterDifficulty = null, DateTime? filterDate = null);
    }
}
