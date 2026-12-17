using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using TeamAliens.Models;

namespace TeamAliens.Models
{
    public class Team
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Motto { get; set; }

        public string Status { get; set; } = "Active";

        public int CaptainId { get; set; }

        [ForeignKey("CaptainId")]
        public Captain Captain { get; set; }

        public List<Astronaut> Astronauts { get; set; }

        public int? MissionId { get; set; }

        [ForeignKey("MissionId")]
        public Mission? Mission { get; set; }
    }
}
