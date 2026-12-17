using Microsoft.EntityFrameworkCore;
using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.ViewModels;

namespace TeamAliens.Services
{
    public class CaptainService : ICaptainService
    {
        private readonly SpaceContext _db;

        public CaptainService(SpaceContext db)
        {
            _db = db;
        }

        public void AddCaptain(CaptainVM vm)
        {
            var newCaptain = new Captain
            {
                Name = vm.Name,
                Surname = vm.Surname,
                Rank = "Lieutenant",
                UserId = vm.UserId
            };

            _db.Captains.Add(newCaptain);
            _db.SaveChanges();
        }

        public bool PromoteToCaptain(int userId)
        {
            var user = _db.Users.Find(userId);

            var captainRole = _db.Roles.FirstOrDefault(x => x.Name == "Captain");

            if (user != null && captainRole != null)
            {
                user.Role = captainRole;

                _db.SaveChanges();

                return true;
            }

            //Rol bulunamazsa veya kullanıcı yoksa
            return false;
        }


        public Captain GetCaptainByUserId(int userId)
        {
            var captain = _db.Captains.FirstOrDefault(c => c.UserId == userId);
            return captain;
        }

        public bool UpdateCaptain(CaptainEditVM vm)
        {
            var captain = _db.Captains.Find(vm.Id);
            if (captain == null) return false;

            captain.Name = vm.Name;
            captain.Surname = vm.Surname;

            _db.SaveChanges();

            return true;
        }
    }
}
