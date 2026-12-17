using System.ComponentModel.DataAnnotations;

namespace TeamAliens.ViewModels
{
    public class MissionCreateVM
    {
        [Required(ErrorMessage = "This field is required!")]
        [Display(Name = "Mission Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please select a difficulty level")]
        [Display(Name = "Difficulty Level")]
        public string Difficulty { get; set; }

        [Required(ErrorMessage = "The mission date must be determined!")]
        [Display(Name = "Mission Date")]
        [DataType(DataType.DateTime)]
        public DateTime MissionDate { get; set; } = DateTime.Today;
    }
}
