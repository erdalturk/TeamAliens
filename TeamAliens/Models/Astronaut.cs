using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeamAliens.Models
{
    public class Astronaut
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Surname { get; set; }

        public int AbilityScore { get; set; }

        public int ProfessionId { get; set; }

        [ForeignKey("ProfessionId")]
        public Profession Profession { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }

        public int? TeamId { get; set; }

        [ForeignKey("TeamId")]
        public Team? Team { get; set; }
    }
}
