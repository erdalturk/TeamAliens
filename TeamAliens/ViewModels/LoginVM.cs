using System.ComponentModel.DataAnnotations;

namespace TeamAliens.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)] //viewde type password yazıp şifre yazarken ******** şeklinde olmasını sağlayacağız.  
        public string Password { get; set; }
    }
}
