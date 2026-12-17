using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;
using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.Services;
using TeamAliens.ViewModels;

namespace TeamAliens.Controllers
{
    public class AstronautController : BaseController
    {
        private readonly IAstronautService _service;
        private readonly SpaceContext _db;

        public AstronautController(IAstronautService service, SpaceContext db)
        {
            _service = service;
            _db=db;
        }

        public IActionResult Create()
        {
            AstronautVM vm = new AstronautVM();

            vm.ProfessionList = _service.ListProfessions();

            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(AstronautVM vm)
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login", "Account");
            }

            var sessionObj = JsonSerializer.Deserialize<SessionVM>(sessionInfo);
            vm.UserId = sessionObj.Id;

            if (!ModelState.IsValid)
            {
                vm.ProfessionList = _service.ListProfessions();
                return View(vm);
            }

            _service.AddAstronaut(vm);
            TempData["Success"] = "Astronaut profile successfully created.";
            return RedirectToAction("Index", "Home");
        }


        [HttpGet]
        public IActionResult MyProfile()
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            var profileAstronaut = _service.GetAstronautProfile(user.Id);

            //eğer kaptansa
            if (profileAstronaut == null)
            {
                TempData["Error"] = "Astronaut profile not found! Are you a Captain?";
                return RedirectToAction("Index", "Home");
            }

            return View(profileAstronaut);
        }



        [HttpGet]
        public IActionResult Edit()
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            var astronaut = _service.GetAstronautByUserId(user.Id);
            if (astronaut == null)
            {
                return NotFound();
            }

            ViewBag.Professions = _db.Professions.ToList();

            var model = new AstronautEditVM
            {
                Id = astronaut.Id,
                Name = astronaut.Name,
                Surname = astronaut.Surname,
                AbilityScore = astronaut.AbilityScore,
                ProfessionId = astronaut.ProfessionId
            };

            return View(model);
        }


        [HttpPost]
        public IActionResult Edit(AstronautEditVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Professions = _db.Professions.ToList();
                return View(model);
            }

            var result = _service.UpdateAstronaut(model);

            if (result)
            {
                TempData["Success"] = "Astronaut profile updated!";                
                return RedirectToAction("MyProfile");
            }

            ViewBag.Error = "Operation Failed!";
            ViewBag.Professions = _db.Professions.ToList();
            return View(model);
        }
    }
}
