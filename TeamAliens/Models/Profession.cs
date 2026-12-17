using System.ComponentModel.DataAnnotations;

namespace TeamAliens.Models
{
    public class Profession
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public List<Astronaut> Astronauts { get; set; }

    }
}
