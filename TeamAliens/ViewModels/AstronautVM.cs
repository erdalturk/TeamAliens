using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TeamAliens.ViewModels
{
    public class AstronautVM
    {
        public int Id { get; set; }

        [Display(Name= "Astronaut Name")]
        [Required(ErrorMessage = "This field is required!")]
        public string Name { get; set; }

        [Display(Name = "Astronaut Surname")]
        [Required(ErrorMessage = "This field is required!")]
        public string Surname { get; set; }

        [Display(Name = "Ability Score")]
        public int AbilityScore { get; set; }

        [Display(Name = "Profession")]
        [Required(ErrorMessage = "Please choose a profession!")]
        public int ProfessionId { get; set; }

        [Display(Name = "Profession")]
        public string? ProfessionName { get; set; }

        public int UserId { get; set; }
        public IEnumerable<SelectListItem>? ProfessionList { get; set; }


    }
}
