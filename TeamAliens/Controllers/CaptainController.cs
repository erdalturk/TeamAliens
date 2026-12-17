using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TeamAliens.Interfaces;
using TeamAliens.ViewModels;
using TeamAliens.Services;

namespace TeamAliens.Controllers
{
    public class CaptainController : BaseController
    {
        private readonly ICaptainService _service;

        public CaptainController(ICaptainService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CaptainVM vm)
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
                return View(vm);
            }

            _service.AddCaptain(vm);

            TempData["Success"] = "Captain profile successfully created. Welcome Lieutenant.";
            return RedirectToAction("Index", "Home");
        }


        [HttpGet]
        public IActionResult Edit()
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            var sessionObj = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            var captain = _service.GetCaptainByUserId(sessionObj.Id);
            if (captain == null) return NotFound();

            var model = new CaptainEditVM
            {
                Id = captain.Id,
                Name = captain.Name,
                Surname = captain.Surname,
                Rank = captain.Rank
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(CaptainEditVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = _service.UpdateCaptain(model);
            if (result)
            {
                TempData["Success"] = "Identity updated, Captain!";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Operation Failed.";
            return View(model);
        }
    }
}
