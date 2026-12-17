using System.ComponentModel.DataAnnotations;

namespace TeamAliens.ViewModels
{
    public class CaptainEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        public string Surname { get; set; }

        public string Rank { get; set; } // Sadece görüntülemek için
    }
}
