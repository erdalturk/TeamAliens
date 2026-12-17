using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.ViewModels;
using TeamAliens.Services;

namespace TeamAliens.Controllers
{
    public class AccountController : Controller
    {
        private readonly SpaceContext _db;
        private readonly IAccountService _service;

        public AccountController(SpaceContext db, IAccountService service)
        {
            _db = db;
            _service = service;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var user = _db.Users.Include(x => x.Role).FirstOrDefault(x => x.Username == vm.Username && x.Password == vm.Password);

            if (user != null)
            {
                SessionVM UserSessionInfo = new SessionVM()
                {
                    Id = user.Id,
                    UserName = user.Username,
                    Role = user.Role.Name,
                    LoginTime = DateTime.Now
                };

                string jsonString = JsonSerializer.Serialize(UserSessionInfo);
                HttpContext.Session.SetString("UserSessionInfo", jsonString);

                //kullanıcı bir astronot ise
                if (user.Role.Name == "Astronaut")
                {
                    var duplicateProfile = _db.Astronauts.FirstOrDefault(x => x.UserId == user.Id);

                    if (duplicateProfile == null)
                    {
                        //böyle bir astronot profili yoksa oluşturma sayfasına git
                        return RedirectToAction("Create", "Astronaut");
                    }
                }

                //kullanıcı bir kaptan ise
                else if (user.Role.Name == "Captain")
                {
                    var duplicateProfile = _db.Captains.FirstOrDefault(x => x.UserId == user.Id);

                    if (duplicateProfile == null)
                    {
                        return RedirectToAction("Create", "Captain");
                    }
                }   

                //kullanıcı kaptan veya astronot olarak daha önce profil oluşturmuşsa
                return RedirectToAction("Index", "Home");

            }

            else
            {
                ViewBag.Error = "Username or password is incorrect";
            }
            return View(vm);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Account");
        }

        public IActionResult VerifyCaptain()
        {
            if (HttpContext.Session.GetString("UserSessionInfo") == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        public IActionResult VerifyCaptain(string promotionCode)
        {
            string CaptainCode = "ALIENS-CPC-033";

            if (promotionCode != CaptainCode)
            {
                ViewBag.Error = "The Academy does not recognize this promotion code.";
                return View();
            }

            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            var sessionObj = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            Role newRole = _service.PromoteToCaptain(sessionObj.Id);

            if (newRole != null)
            {
                sessionObj.Role = newRole.Name;

                // Session'ı yeni rol bilgisiyle tekrar kaydediyoruz
                string newSessionInfo = JsonSerializer.Serialize(sessionObj);
                HttpContext.Session.SetString("UserSessionInfo", newSessionInfo);

                TempData["Success"] = "Promotion successful! Welcome to your new rank, Captain.";

                // Kaptan profilini oluşturması için yönlendiriyoruz
                return RedirectToAction("Create", "Captain");
            }
            else
            {
                ViewBag.Error = "Operation failed.";
                return View();
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                //kayıt olurken boş bırakılan alan varsa doldurulması için doldurulduğu kadarıyla kayıt formunu yeniden ekrana getirdik.
                return View(vm);
            }

            string result = _service.RegisterUser(vm);

            if (result == "OK")
            {
                TempData["Success"] = "Registration successful. You can log in.";
                return RedirectToAction("Login");
            }

            else
            {
                ViewBag.Error = result;

                return View(vm);
            }
        }


        
        [HttpGet]
        public IActionResult Settings()
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login");
            }

            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);
            ViewBag.UserRole = user.Role;

            return View();
        }

        [HttpPost]
        public IActionResult DeleteAccount()
        {
            var sessionInfo = HttpContext.Session.GetString("UserSessionInfo");
            if (string.IsNullOrEmpty(sessionInfo))
            {
                return RedirectToAction("Login");
            }

            var user = JsonSerializer.Deserialize<SessionVM>(sessionInfo);

            bool result = _service.DeleteUserAccount(user.Id);

            if (result)
            {
                HttpContext.Session.Clear();
                TempData["Success"] = "Your command has ended. Account deleted successfully.";
                return RedirectToAction("Login");
            }
            else
            {
                TempData["Error"] = "Critical error! Could not delete account.";
                return RedirectToAction("Settings");
            }
        }
    }
}