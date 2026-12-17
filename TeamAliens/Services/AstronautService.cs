using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.ViewModels;

namespace TeamAliens.Services
{
    public class AstronautService : IAstronautService
    {
        private readonly SpaceContext _db;

        public AstronautService(SpaceContext db)
        {
            _db = db;
        }
        public void AddAstronaut(AstronautVM vm)
        {
            var newAstronaut = new Astronaut
            {
                Name = vm.Name,
                Surname = vm.Surname,
                AbilityScore = 0,
                ProfessionId = vm.ProfessionId,
                UserId = vm.UserId,
            };

            _db.Astronauts.Add(newAstronaut);
            _db.SaveChanges();
        }

        public List<SelectListItem> ListProfessions()
        {
            List<SelectListItem> professionList = new List<SelectListItem>();

            var list = _db.Professions.ToList();

            foreach (var profession in list)
            {
                var professions = new SelectListItem
                {
                    Text = profession.Name, //Dropboxta görülecek
                    Value = profession.Id.ToString() //arkaplan id olarak algılayacak
                };

                professionList.Add(professions);
            }

            return professionList;
        }

        public AstronautProfileVM GetAstronautProfile(int userId)
        {
            // Astronotla ilişkili tablolardan lazım olanlar
            // iki kere takıma gitmemizin sebebi takımla beraber mission bilgisi ve kaptan bilgisini bulmak
            // kaptan bilgisini missiondan bulmamamızın sebebi takımın görevi olmasa da kaptanının olması
            var astronaut = _db.Astronauts.Include(p => p.Profession).Include(a => a.Team).ThenInclude(t => t.Mission)
                .Include(a => a.Team).ThenInclude(t => t.Captain).FirstOrDefault(a => a.UserId == userId);

            if (astronaut == null) return null;

            var vm = new AstronautProfileVM
            {
                FullName = $"{astronaut.Name} {astronaut.Surname}",
                Profession = astronaut.Profession.Name,
                AbilityScore = astronaut.AbilityScore,
                TeamName = astronaut.Team != null ? astronaut.Team.Name : "Not Assigned",
                CurrentMission = (astronaut.Team?.Mission != null) ? astronaut.Team.Mission.Name : "No Active Mission",
                CaptainName = (astronaut.Team?.Captain != null) ?
                $"{astronaut.Team.Captain.Name} {astronaut.Team.Captain.Surname}" : "Unknown"
            };

            return vm;
        }


        public Astronaut GetAstronautByUserId(int userId)
        {
            var astronaut = _db.Astronauts.Include(a => a.Profession).FirstOrDefault(a => a.UserId == userId);
            return astronaut;
        }

        public bool UpdateAstronaut(AstronautEditVM vm)
        {
            var astronaut = _db.Astronauts.Find(vm.Id);
            if (astronaut == null) return false;

            astronaut.Name = vm.Name;
            astronaut.Surname = vm.Surname;
            astronaut.ProfessionId = vm.ProfessionId;

            _db.SaveChanges();
            return true;
        }
    }
}
