using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeamAliens.Models
{
    public class Captain
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Surname { get; set; }

        public string Rank { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        // Kaptanın kurduğu Takımlar
        public List<Team> Teams { get; set; }

        // Bu Kaptanın yönettiği Görevler
        public List<Mission> Missions { get; set; }

    }
}
