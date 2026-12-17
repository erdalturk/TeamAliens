using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using System.Text.Json;
using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.ViewModels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TeamAliens.Controllers
{
    public class MissionController : BaseController
    {
        private readonly IMissionService _service;
        private readonly SpaceContext _db;
        public MissionController(IMissionService service, SpaceContext db)
        {
            _service = service;
            _db = db;
        }


        [HttpGet]
        public IActionResult Index(string searchName, string filterDifficulty, DateTime? filterDate)
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login", "Account");
            }
            
            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            
            var missions = _service.GetAllMissions(searchName, filterDifficulty, filterDate);

            // Kullanıcının seçtiği filtreler ekranda silinmesin diye geri gönderiyoruz
            ViewBag.SearchName = searchName;
            ViewBag.FilterDifficulty = filterDifficulty;

            ViewBag.FilterDate = filterDate.HasValue ? filterDate.Value.ToString("yyyy-MM-dd") : "";

            var model = new MissionBoardVM
            {
                AvailableMissions = missions,
                IdleTeams = _service.GetIdleTeams(user.Id)
            };

            return View(model);
        }


        [HttpPost]
        public IActionResult AssignMission(int teamId, int missionId)
        {
            bool result = _service.AssignMission(teamId, missionId);

            if (result)
            {
                TempData["Success"] = "The team has been successfully assigned to the task! Good luck, Captain. 🚀";
            }
            else
            {
                TempData["Error"] = "Error: Team or mission not found.";
            }

            return RedirectToAction("Index");
        }

        
        [HttpPost]
        public IActionResult CompleteMission(int teamId)
        {
            string resultMessage = _service.CompleteMission(teamId);

            //contains mantığı -> "......." içeriyorsa onu getir.
            if (resultMessage.ToUpper().Contains("SUCCESSFUL"))
            {
                TempData["Success"] = resultMessage;
            }
            else
            {
                TempData["Error"] = resultMessage;
            }

            return RedirectToAction("MyFleet", "Team");
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View(new MissionCreateVM());
        }


        [HttpPost]
        public IActionResult Create(MissionCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            var captain = _db.Captains.FirstOrDefault(c => c.UserId == user.Id);

            if (captain == null)
            {
                TempData["Error"] = "Captain profile not found! Please obtain rank first";
                return RedirectToAction("VerifyCaptain", "Account");
            }

            var newMission = new Mission
            {
                Name = vm.Name,
                Difficulty = vm.Difficulty,
                MissionDate = vm.MissionDate,
                CaptainId = captain.Id,
                Teams = new List<Team>()
            };

            _service.CreateMission(newMission);

            TempData["Success"] = "The mission has been broadcasted to the galaxy! 🌌";

            return RedirectToAction("Index");
        }



    }
}
