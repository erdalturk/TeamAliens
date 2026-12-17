using System.ComponentModel.DataAnnotations;

namespace TeamAliens.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "This field is required!")]
        [Display(Name = "Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "This field is required!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "This field is required!")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The passwords don't match!")] 
        // Compare, şifreler uyuşmadığında model state'i false döndüren bir attribute
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
