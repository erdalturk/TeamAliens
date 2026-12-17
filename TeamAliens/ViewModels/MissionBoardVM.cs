using TeamAliens.Models;

namespace TeamAliens.ViewModels
{
    public class MissionBoardVM
    {
        public List<Mission> AvailableMissions { get; set; }

        //Kaptanın görevi olmayan takımları
        public List<Team> IdleTeams { get; set; }

        //seçilen görev
        public int SelectedMissionId { get; set; }

        //seçildiği takım
        public int SelectedTeamId { get; set; }
    }
}
