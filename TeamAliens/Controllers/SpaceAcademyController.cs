using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.ViewModels;
using TeamAliens.Services;
using static TeamAliens.ViewModels.SpaceAcademyVM;

namespace TeamAliens.Controllers
{
    public class SpaceAcademyController : BaseController
    {
        private readonly ISpaceAcademyService _service;
        private readonly SpaceContext _db;

        public SpaceAcademyController(ISpaceAcademyService service, SpaceContext db)
        {
            _service = service;
            _db = db;
        }
        

        public IActionResult Index()
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            // Kaptansa Kaptan Sınavına, Astronotsa Yetenek Testine
            if (user.Role == "Captain")
            {
                return RedirectToAction("RankTest");
            }
            else
            {
                return RedirectToAction("AbilityTest");
            }
        }


        [HttpGet]
        public IActionResult AbilityTest()
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            var astronaut = _db.Astronauts.FirstOrDefault(a => a.UserId == user.Id);

            if (astronaut != null)
            {
                ViewBag.CurrentScore = astronaut.AbilityScore;
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public IActionResult SubmitAbilityTest(SpaceAcademyVM.AbilityTestVM vm)
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            int newScore = _service.CalculateAstronautScore(vm, user.Id);

            TempData["Success"] = $"The test is complete! Your new Ability Score is:{newScore}";

            return RedirectToAction("AbilityTest");
        }


        [HttpGet]
        public IActionResult RankTest()
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            // Mevcut rütbeyi göstermek için
            var captain = _db.Captains.FirstOrDefault(c => c.UserId == user.Id);

            if (captain != null)
            {
                ViewBag.CurrentRank = captain.Rank;
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public IActionResult SubmitRankTest(SpaceAcademyVM.RankTestVM vm)
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            string resultMessage = _service.PromoteCaptain(vm, user.Id);

            TempData["Success"] = resultMessage;

            return RedirectToAction("RankTest");
        }
    }
}
