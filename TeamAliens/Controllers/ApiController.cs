using Microsoft.AspNetCore.Mvc;
using TeamAliens.Data; 
using TeamAliens.Models; 

namespace TeamAliens.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly SpaceContext _db;

        public ApiController(SpaceContext db)
        {
            _db = db;
        }

        //URL: https://localhost:7026/api/Api/GetAstronauts
        [HttpGet("GetAstronauts")]
        public IActionResult GetAstronauts()
        {
            var astronauts = _db.Astronauts
                .Select(a => new {
                    Ad = a.Name,
                    Soyad = a.Surname,
                    YetenekPuani = a.AbilityScore
                }).ToList();

            return Ok(astronauts);
        }

        // URL: https://localhost:7026/api/Api/AddUser
        [HttpPost("AddUser")]
        public IActionResult AddUser([FromBody] User newUser)
        {
            if (newUser == null) return BadRequest("Veri boş!");

            // Veritabanına kaydet
            _db.Users.Add(newUser);
            _db.SaveChanges();

            return Ok(new { mesaj = "Yeni kullanıcı başarıyla eklendi!", id = newUser.Id });
        }
    }
}