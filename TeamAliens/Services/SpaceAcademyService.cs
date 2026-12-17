using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.ViewModels;
using static TeamAliens.ViewModels.SpaceAcademyVM;

namespace TeamAliens.Services
{
    public class SpaceAcademyService : ISpaceAcademyService
    {
        private readonly SpaceContext _db;

        public SpaceAcademyService(SpaceContext db)
        {
            _db = db;
        }

        public int CalculateAstronautScore(SpaceAcademyVM.AbilityTestVM vm, int userId)
        {
            var astronaut = _db.Astronauts.FirstOrDefault(a => a.UserId == userId);
            if (astronaut == null) return 0;

            int totalCorrect = vm.Question1 + vm.Question2 + vm.Question3 + vm.Question4 + vm.Question5 +
                               vm.Question6 + vm.Question7 + vm.Question8 + vm.Question9 + vm.Question10;

            int totalScore = totalCorrect * 10; 

            astronaut.AbilityScore = totalScore;

            _db.SaveChanges();

            return totalScore;
        }

        public string PromoteCaptain(SpaceAcademyVM.RankTestVM vm, int userId)
        {
            var captain = _db.Captains.FirstOrDefault(c => c.UserId == userId);
            if (captain == null)
            {
                return "Hata: Captain profile not found";
            }

            //questionlar 1-0 olarak gelecek 7 tane geldiyse 70 puan olacak
            int totalCorrect = vm.Question1 + vm.Question2 + vm.Question3 + vm.Question4 + vm.Question5 +
                               vm.Question6 + vm.Question7 + vm.Question8 + vm.Question9 + vm.Question10;

            int score = totalCorrect * 10;
            string message = $"Exam Result: {score}\nYour rank has not changed.";

            if (score >= 80)
            {
                captain.Rank = "Admiral";
                message = $"Congratulations Admiral! You have been promoted to 'Admiral' with a score of {score}! 🎖️";
            }
            else if (score >= 50)
            {
                captain.Rank = "Commander";
                message = $"Successful! You have been promoted to 'Commander' rank with {score} points. 🏅";
            }
            else
            {
                message = $"Your score: {score}\nYou need at least 70 points for promotion. Work a little harder, {captain.Rank}.";
            }

            _db.SaveChanges();
            return message;
        }
    }
}
