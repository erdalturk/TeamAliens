using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.Services;
using Microsoft.EntityFrameworkCore;

namespace TeamAliens.Services
{
    public class MissionService : IMissionService
    {
        private readonly SpaceContext _db;

        public MissionService(SpaceContext db)
        {
            _db = db;
        }


        public List<Team> GetIdleTeams(int userId)
        {
            var captain = _db.Captains.FirstOrDefault(c => c.UserId == userId);
            if (captain == null)
            {
                return new List<Team>();
            }

            var idleTeams = _db.Teams.Include(t => t.Astronauts).Where(t => t.CaptainId == captain.Id && t.MissionId == null).ToList();
            return idleTeams;
        }


        public bool AssignMission(int teamId, int missionId)
        {
            var team = _db.Teams.Find(teamId);
            var mission = _db.Missions.Find(missionId);

            if (team != null && mission != null)
            {
                team.MissionId = missionId;

                _db.SaveChanges();

                return true;
            }
            return false;
        }

        // Göreve Çıkma
        public string CompleteMission(int teamId)
        {
            // Takım içindeki astronotlar ve gittikleri görev
            var team = _db.Teams.Include(t => t.Astronauts).Include(t => t.Mission).FirstOrDefault(t => t.Id == teamId);

            if (team == null || team.Mission == null)
            {
                return "Hata: Team not on mission";
            }

            // takım gücü hesaplama

            double teamPower = 0;
            if (team.Astronauts.Any())
            {
                // Astronotların yetenek puanı ortalaması
                teamPower = team.Astronauts.Average(a => a.AbilityScore);
            }

            // string olan difficulty'i sayısala çevirme
            int difficulty = 50; // Varsayılan
            string diffText = team.Mission.Difficulty.ToLower();

            if (diffText.Contains("easy"))
            {
                difficulty = 40;
            }

            else if (diffText.Contains("medium"))
            {
                difficulty = 65;
            }

            else if (diffText.Contains("hard"))
            {
                difficulty = 85;
            }

            // görev sonucu için rastgele sayı üretiyoruz
            Random rnd = new Random();

            int diceRoll = rnd.Next(1, 101);

            bool isSuccess = false;

            //teampower difficultyden yüksek kazanma olasılığını sayıyı düşük tutarak arttırdık

            if (teamPower >= difficulty)
            {
                if (diceRoll > 20) isSuccess = true;
            }
            else
            {
                if (diceRoll > 70) isSuccess = true;
            }


            string missionName = team.Mission.Name;

            team.MissionId = null; // Takım artık boşta, MissionId'yi siliyoruz

            _db.SaveChanges();

            if (isSuccess)
            {
                return $"SUCCESSFUL! 🏆 Team {team.Name} completed mission '{missionName}'.\n(Power: {teamPower:0} / Difficulty: {difficulty})";
            }
            else
            {
                return $"FAILED! 💥 Team {team.Name} failed to complete mission '{missionName}'. " +
                    $"The spaceship sustained heavy damage and retreated.\n(Power: {teamPower:0} / Difficulty: {difficulty})";
            }
        }

        public void CreateMission(Mission mission)
        {
            _db.Missions.Add(mission);
            _db.SaveChanges();
        }


        public List<Mission> GetAllMissions(string searchName = null, string filterDifficulty = null, DateTime? filterDate = null)
        {
            var filter = _db.Missions.Include(m => m.Captain).ThenInclude(c => c.User).AsQueryable();

            // İsim Filtresi
            if (!string.IsNullOrEmpty(searchName))
            {
                filter = filter.Where(m => m.Name.Contains(searchName));
            }

            // Zorluk Filtresi. All sözcüğü "seçiniz" gibi bi ifade. seçildiğinde filtrelere göre tüm seviyelerdeki görevler gelir.
            if (!string.IsNullOrEmpty(filterDifficulty) && filterDifficulty != "All")
            {
                filter = filter.Where(m => m.Difficulty == filterDifficulty);
            }

            // TARİH FİLTRESİ
            if (filterDate.HasValue)
            {
                filter = filter.Where(m => m.MissionDate.Date == filterDate.Value.Date);
            }

            return filter.ToList();
        }
    }
}
