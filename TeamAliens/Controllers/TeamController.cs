using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TeamAliens.Interfaces;
using TeamAliens.ViewModels;
using TeamAliens.Services;

namespace TeamAliens.Controllers
{
    public class TeamController : BaseController
    {
        private readonly ITeamService _service;

        public TeamController(ITeamService service)
        {
            _service = service;
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TeamCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");

            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            bool isSuccess = _service.CreateTeam(vm, user.Id);

            if (isSuccess)
            {
                TempData["Success"] = "The team was successfully established!";
                return RedirectToAction("MyFleet");
            }

            TempData["Error"] = "Only captains can form teams; otherwise, a mistake has occurred.";
            return View(vm);
        }

        

        [HttpPost]
        public IActionResult RemoveFromTeam(int astronautId)
        {
            bool isSuccess = _service.RemoveAstronautFromTeam(astronautId);

            if (isSuccess)
            {
                TempData["Success"] = "The astronaut was removed from the team.";
            }
            else
            {
                TempData["Error"] = "The astronaut was not found, or an error occurred.";
            }

            // İşlemden sonra Kaptan'ın kendi birliklerini gördüğü sayfaya dönüyoruz
            return RedirectToAction("MyFleet");
        }


        [HttpGet]
        public IActionResult MyFleet(string filterStatus, string searchName)
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            if (string.IsNullOrEmpty(filterStatus))
            {
                filterStatus = "All";
            }

            var myTeams = _service.GetMyFleet(user.Id, filterStatus, searchName);

            //filtreler ekranda seçili gözüksün diye
            ViewBag.FilterStatus = filterStatus;
            ViewBag.SearchName = searchName;

            return View(myTeams);
        }


        [HttpPost]
        public IActionResult DeleteTeam(int id)
        {
            bool result = _service.DeleteTeam(id);

            if (result)
            {
                TempData["Success"] = "The team was successfully disbanded";
            }
            else
            {
                TempData["Error"] = "Operation failed";
            }

            return RedirectToAction("MyFleet");
        }


        [HttpGet]
        public IActionResult TeamDetails(int id)
        {
            var team = _service.GetTeamDetails(id);

            if (team == null)
            {
                TempData["Error"] = "Team not found";
                return RedirectToAction("MyFleet");
            }

            return View(team);
        }


        [HttpGet]
        public IActionResult ChooseAstronaut(int teamId, string searchName, string filterProfession, int? minScore, int? maxScore)
        {
            if (string.IsNullOrEmpty(filterProfession)) filterProfession = "All";

            var availableAstronauts = _service.GetAvailableAstronauts(searchName, filterProfession, minScore, maxScore);

            // 3. Hedef Takım Bilgilerini Taşı (Aynen koruyoruz)
            ViewBag.TargetTeamId = teamId;

            var team = _service.GetTeamDetails(teamId);
            if (team != null)
            {
                ViewBag.TargetTeamName = team.Name;
            }
            else
            {
                ViewBag.TargetTeamName = "Unknown Squad";
            }

            //filtreler korunsun.
            ViewBag.SearchName = searchName;
            ViewBag.FilterProfession = filterProfession;
            ViewBag.MinScore = minScore;
            ViewBag.MaxScore = maxScore;

            return View(availableAstronauts);
        }


        [HttpPost]
        public IActionResult AddToTeam(int astronautId, int teamId)
        {
            bool result = _service.AddAstronautToTeam(astronautId, teamId);

            if (result)
            {
                TempData["Success"] = "The astronaut has been assigned to the team";
            }
            else
            {
                TempData["Error"] = "Operation Failed";
            }

            //işlem bitince takım detayına git
            return RedirectToAction("TeamDetails", new { id = teamId });
        }
    }
}
