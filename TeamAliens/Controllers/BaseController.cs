using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using System.Text.Json;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.Services;
using TeamAliens.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using TeamAliens.Data;

namespace TeamAliens.Controllers
{
    public class BaseController : Controller
    {
        SystemLog LogRecord = new SystemLog();
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string controllerName = context.RouteData.Values["controller"]?.ToString();
            string actionName = context.RouteData.Values["action"]?.ToString();
            string ipAddress = context.HttpContext.Connection.RemoteIpAddress?.ToString();

            var session = HttpContext.Session.GetString("UserSessionInfo");

            // Login ve Register her zaman açık olmalı (Sonsuz döngüyü engeller)
            if (controllerName == "Account" && (actionName == "Login" || actionName == "Register"))
            {
                LogSave(context, "Misafir", null, controllerName, actionName, ipAddress);
                base.OnActionExecuting(context);
                return;
            }

            if (session == null)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            var user = JsonSerializer.Deserialize<SessionVM>(session);

            bool yetkiVarMi = true;

            // A. Kaptan Kısıtları
            string[] captainOnlyControllers = { "Team", "Mission" };
            if (captainOnlyControllers.Contains(controllerName) && user.Role != "Captain") yetkiVarMi = false;

            if (controllerName == "Captain" && actionName == "Edit" && user.Role != "Captain") yetkiVarMi = false;
            if (controllerName == "SpaceAcademy" && actionName == "RankTest" && user.Role != "Captain") yetkiVarMi = false;

            // B. Astronot Kısıtları
            if (controllerName == "Astronaut" && (actionName == "MyProfile" || actionName == "EditProfile") && user.Role != "Astronaut") yetkiVarMi = false;
            if (controllerName == "SpaceAcademy" && actionName == "AbilityTest" && user.Role != "Astronaut") yetkiVarMi = false;

            // C. Özel Durumlar (Kaptan bir daha Verify yapamaz)
            if (controllerName == "Account" && actionName == "VerifyCaptain" && user.Role == "Captain") yetkiVarMi = false;

            // D. Create Sayfaları (Zaten kayıtlıysa bir daha giremez)
            // D. Create Sayfaları Kontrolü
            if (actionName == "Create")
            {
                // Context'i servislerden çekiyoruz
                var db = context.HttpContext.RequestServices.GetService<SpaceContext>();

                if (db != null) // Güvenlik kontrolü
                {
                    if (controllerName == "Astronaut")
                    {
                        // Eğer astronot kaydı varsa engelle
                        if (db.Astronauts.Any(x => x.UserId == user.Id)) yetkiVarMi = false;
                    }
                    else if (controllerName == "Captain")
                    {
                        // Eğer kaptan kaydı varsa engelle
                        if (db.Captains.Any(x => x.UserId == user.Id)) yetkiVarMi = false;
                    }
                }
            }

            // 5. YETKİ YOKSA ANA SAYFAYA AT
            if (!yetkiVarMi)
            {
                context.Result = RedirectToAction("Index", "Home");
                return;
            }

            // 6. LOG KAYDINI OLUŞTUR VE YAZ
            LogSave(context, user.UserName, user.Id, controllerName, actionName, ipAddress);

            
            
            base.OnActionExecuting(context);
        }


        private void LogSave(ActionExecutingContext context, string userName, int? userId, string controller, string action, string ipAddress)
        {
            var logService = context.HttpContext.RequestServices.GetService<ISystemLogService>();
            if (logService != null)
            {
                LogRecord.Controller = controller;
                LogRecord.Action = action;
                LogRecord.Date = DateTime.Now;
                LogRecord.IpAddress = ipAddress;
                LogRecord.UserName = userName;
                LogRecord.UserId =  userId;
                logService.AddLog(LogRecord);
            }
        }

    }
}
