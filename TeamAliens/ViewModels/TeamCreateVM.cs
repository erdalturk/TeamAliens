using System.ComponentModel.DataAnnotations;
using TeamAliens.Models;

namespace TeamAliens.ViewModels
{
    public class TeamCreateVM
    {
        [Required(ErrorMessage = "Captain, an anonymous team cannot be formed!")]
        [Display(Name = "Team Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "You need to write a slogan that will motivate your team.")]
        [Display(Name = "Motto")]
        public string Motto { get; set; }

        public List<Astronaut>? AvailableAstronauts { get; set; }
    }
}
