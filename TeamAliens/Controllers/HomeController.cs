using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.ViewModels;
using TeamAliens.Services;

namespace TeamAliens.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ITeamService _teamService;

        public HomeController(ITeamService teamService)
        {
            _teamService = teamService;
        }

        public IActionResult Index()
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");

            string mainTitle = "Welcome Passenger";
            string subTitle = "Are you ready to explore the depths of the universe?";

            if (sessionInfo != null)
            {
                var sessionObj = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

                ViewBag.UserName = sessionObj.UserName;

                if (sessionObj.Role == "Captain")
                {
                    mainTitle = "Welcome Captain";
                    subTitle = "The systems are ready. We await your orders.";
                }
                else // Kaptan deðilse Astronottur
                {
                    mainTitle = "Welcome Astronaut";
                    subTitle = "Equipment check complete. You're ready for duty.";
                }
            }

            ViewBag.MainTitle = mainTitle;
            ViewBag.SubTitle = subTitle;

            // GALERÝ
            var galleryData = _teamService.GetTeamsForGallery();

            return View(galleryData);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
