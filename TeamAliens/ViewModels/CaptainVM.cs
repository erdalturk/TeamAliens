using System.ComponentModel.DataAnnotations;

namespace TeamAliens.ViewModels
{
    public class CaptainVM
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Display(Name = "Captain Name")]
        [Required(ErrorMessage = "This field is required!")]
        public string Name { get; set; }

        [Display(Name = "Captain Surname")]
        [Required(ErrorMessage = "This field is required!")]
        public string Surname { get; set; }

    }
}
