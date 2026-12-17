using Microsoft.EntityFrameworkCore;
using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.ViewModels;

namespace TeamAliens.Services
{
    public class TeamService : ITeamService
    {
        private readonly SpaceContext _db;

        public TeamService(SpaceContext db)
        {
            _db=db;
        }

        public bool CreateTeam(TeamCreateVM vm, int userId)
        {
            var captain = _db.Captains.FirstOrDefault(c => c.UserId == userId);

            if (captain == null)
            {
                // Eğer kaptan bulunamazsa false dön ve işlemi bitir
                return false;
            }

            var newTeam = new Team
            {
                Name = vm.Name,
                Motto = vm.Motto,
                CaptainId = captain.Id,
                Status = "Active"
            };

            _db.Teams.Add(newTeam);
            _db.SaveChanges();

            return true;
        }


        public List<Astronaut> GetAvailableAstronauts(
            string searchName = null, string filterProfession = "All", int? minScore = null, int? maxScore = null)
        {
            var filter = _db.Astronauts.Include(a => a.Profession).Where(x => x.TeamId == null).AsQueryable();

            if (!string.IsNullOrEmpty(searchName))
            {
                searchName = searchName.ToLower();

                // adında veya soyadında bu metin var mı?
                filter = filter.Where(a => a.Name.ToLower().Contains(searchName) || a.Surname.ToLower().Contains(searchName));
            }


            if (!string.IsNullOrEmpty(filterProfession) && filterProfession != "All")
            {
                filter = filter.Where(a => a.Profession.Name == filterProfession);
            }

            // Alt Limit
            if (minScore.HasValue)
            {
                filter = filter.Where(a => a.AbilityScore >= minScore.Value);
            }

            // Üst Limit
            if (maxScore.HasValue)
            {
                filter = filter.Where(a => a.AbilityScore <= maxScore.Value);
            }

            // en yüksek puana göre listelensin
            return filter.OrderByDescending(a => a.AbilityScore).ToList();
        }


        public bool AddAstronautToTeam(int astronautId, int teamId)
        {
            var astronaut = _db.Astronauts.Find(astronautId);
            if (astronaut != null)
            {
                astronaut.TeamId = teamId; // Astronotu takıma bağladık

                _db.SaveChanges(); //Sadece astronotun team idsini güncelledik böylece takımdaki astronotlar listesine oto eklendi
                
                return true;
            }

            return false;
        }

        public bool RemoveAstronautFromTeam(int astronautId)
        {
            var astronaut = _db.Astronauts.Find(astronautId);

            if(astronaut != null)
            {
                astronaut.TeamId = null;

                _db.SaveChanges(); //astronotu sistemden silmedik sadece idsini null yaparak takımdan çıkardık

                return true;
            }

            return false;
        }

        public List<TeamGalleryVM> GetTeamsForGallery()
        {
            var teamsFromDb = _db.Teams.Include(x => x.Captain).Include(x => x.Mission).Include(x => x.Astronauts).
                ThenInclude(x=>x.Profession).ToList();

            List<TeamGalleryVM> galleryList = new List<TeamGalleryVM>();

            // Veritabanından gelen her bir takımı vm'imize aktardık
            foreach (var team in teamsFromDb)
            {
                // Boş vm
                var vm = new TeamGalleryVM();

                vm.TeamId = team.Id;
                vm.TeamName = team.Name;
                vm.Motto = team.Motto;
                vm.Crew = team.Astronauts.ToList(); // Astronot listesini aktar

                vm.ImageUrl = $"https://loremflickr.com/500/300/space,galaxy,spacecraft?lock={team.Id}";

                if (team.Captain != null)
                {
                    vm.CaptainName = team.Captain.Name;

                    vm.CaptainRank = team.Captain.Rank;
                }
                else
                {
                    vm.CaptainName = "not assigned";
                    vm.CaptainRank = "";
                }

                if (team.Mission != null)
                {
                    vm.MissionName = team.Mission.Name;
                    
                    string zorluk = team.Mission.Difficulty.ToLower();

                    if (zorluk == "easy")
                    {
                        vm.MissionDifficulty = 1;
                    }
                    else if (zorluk == "medium")
                    {
                        vm.MissionDifficulty = 2;
                    }
                    else if (zorluk == "hard")
                    {
                        vm.MissionDifficulty = 3;
                    }
                    else
                    {
                        vm.MissionDifficulty = 1; // difficulty belirtilmediyse
                    }
                }
                else
                {
                    vm.MissionName = "Mission Awaiting";
                    vm.MissionDifficulty = 0;
                }

                galleryList.Add(vm);
            }

            return galleryList;
        }

        public List<Team> GetMyFleet(int userId, string filterStatus = "All", string searchName = null)
        {
            // Kaptanın takımları, astronotları ve görevlerini çağırdık
            var filter = _db.Teams.Include(t => t.Astronauts).Include(t => t.Mission)
                .Where(t => t.Captain.UserId == userId).AsQueryable();

            if (string.IsNullOrEmpty(filterStatus)) filterStatus = "All";
            filterStatus = filterStatus.Trim();

            //Durum Filtresi
            if (filterStatus == "Idle")
            {
                filter = filter.Where(t => t.MissionId == null); // Görevi olmayanlar
            }

            else if (filterStatus == "OnMission")
            {
                filter = filter.Where(t => t.MissionId != null); // Görevi olanlar
            }

            //İsim Filtresi
            if (!string.IsNullOrEmpty(searchName))
            {
                filter = filter.Where(t => t.Name.ToLower().Contains(searchName.ToLower()));
            }

            return filter.ToList();
        }

        public bool DeleteTeam(int teamId)
        {
            var team = _db.Teams.Include(t => t.Astronauts).FirstOrDefault(t => t.Id == teamId);

            if (team == null)
            {
                return false;
            }

            // Astronotları koruma altına al (Takımsız yap)
            foreach (var astronaut in team.Astronauts)
            {
                astronaut.TeamId = null;
            }

            _db.Teams.Remove(team);
            _db.SaveChanges();

            return true;
        }


        public Team GetTeamDetails(int teamId)
        {
            var detail = _db.Teams.Include(t => t.Mission).Include(t => t.Astronauts).
                ThenInclude(a => a.Profession).FirstOrDefault(t => t.Id == teamId);

            return detail;
        }
    }
}
