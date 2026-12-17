using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TeamAliens.ViewModels
{
    public class AstronautEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        public string Surname { get; set; }
        
        public int AbilityScore { get; set; }

        [Required(ErrorMessage = "Profession is required")]
        public int ProfessionId { get; set; }
    }
}
