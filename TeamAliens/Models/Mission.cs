using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace TeamAliens.Models
{
    public class Mission
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime MissionDate { get; set; }

        public string Difficulty { get; set; }

        public int CaptainId { get; set; }

        [ForeignKey("CaptainId")]
        public Captain Captain { get; set; }

        public List<Team>Teams { get; set; }

    }
}
