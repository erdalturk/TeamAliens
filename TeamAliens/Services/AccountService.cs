using Microsoft.EntityFrameworkCore;
using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.ViewModels;

namespace TeamAliens.Services
{
    public class AccountService : IAccountService
    {
        private readonly SpaceContext _db;

        public AccountService(SpaceContext db)
        {
            _db=db;
        }

        public User Login(LoginVM vm)
        {
            var user = _db.Users.Include(x => x.Role).FirstOrDefault(x => x.Username == vm.Username && x.Password == vm.Password);
            return user;
        }

        public Role PromoteToCaptain(int userId)
        {
            var user = _db.Users.Find(userId);
            if (user == null) return null;

            var captainRole = _db.Roles.FirstOrDefault(x => x.Name == "Captain");
            if (captainRole == null) return null;

            user.Role = captainRole;

            var astronautEntry = _db.Astronauts.FirstOrDefault(a => a.UserId == userId);

            if (astronautEntry != null)
            {
                _db.Astronauts.Remove(astronautEntry);
            }

            _db.SaveChanges();
            
            return captainRole;
        }

        public string RegisterUser(RegisterVM vm)
        {
            //kayıt olan kişiler default olarak Astronaut olarak algılanacak daha sonra Captain Promotion Code(CPC) ile terfi olacaklar.
            var defaultRole = _db.Roles.FirstOrDefault(x => x.Name == "Astronaut");

            if (defaultRole == null)
            {
                return "The 'Astronaut' role was not found in the system.";
            }

            var duplicateUser = _db.Users.FirstOrDefault(x=>x.Username == vm.Username);

            if (duplicateUser != null )
            {
                return "This username already exists";
            }

            //daha önce böyle bir kullanıcı yoksa bu yeni kullanıcının bilgilerini gerçek bir user nesnesine çeviriyoruz.
            User newUser = new User()
            {
                Username = vm.Username,
                Password = vm.Password,
                Role = defaultRole
            };

            _db.Users.Add(newUser);
            _db.SaveChanges();

            //controller dönen return mesajını if ile kontrol edip eğer OK yazıyorsa işlemlerin başarıyla gerçekleştiğini anlayacak.
            return "OK";
        }


        public bool DeleteUserAccount(int userId)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return false;

            var captain = _db.Captains.Include(c => c.Teams).ThenInclude(t => t.Astronauts).
                Include(c => c.Missions).ThenInclude(m => m.Teams).FirstOrDefault(c => c.UserId == userId);

            //kaptansa
            if (captain != null)
            {
                foreach (var mission in captain.Missions.ToList())
                {
                    if (mission.Teams != null && mission.Teams.Any())
                    {
                        foreach (var teamOnMission in mission.Teams)
                        {
                            teamOnMission.MissionId = null;
                        }
                    }
                    //ilişkileri kesip görevi sildik
                    _db.Missions.Remove(mission);
                }

               
                foreach (var team in captain.Teams.ToList())
                {
                    foreach (var astro in team.Astronauts)
                    {
                        astro.TeamId = null;
                    }

                    // astronotları koruyup takımı sildik
                    _db.Teams.Remove(team);
                }

                // en son kaptanı sildik
                _db.Captains.Remove(captain);
            }

            // astronotsa
            var astronaut = _db.Astronauts.FirstOrDefault(a => a.UserId == userId);
            
            if (astronaut != null)
            {
                _db.Astronauts.Remove(astronaut);
            }

            //USER HESABINI SİL VE KAYDET
            _db.Users.Remove(user);
            _db.SaveChanges();

            return true;
        }
    }
}
