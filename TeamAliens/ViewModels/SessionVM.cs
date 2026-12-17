using TeamAliens.Models;

namespace TeamAliens.ViewModels
{
    public class SessionVM
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Role { get; set; } // "Captain" veya "Astronaut"
        public DateTime LoginTime { get; set; }
    }
}
