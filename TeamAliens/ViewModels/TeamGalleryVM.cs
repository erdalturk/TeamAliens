using TeamAliens.Models;

namespace TeamAliens.ViewModels
{
    public class TeamGalleryVM
    {
        //tıklayınca hangi takımın verisinin gelmesi gerektiğini anlamak için
        public int TeamId { get; set; }

        public string TeamName { get; set; }

        public string Motto { get; set; } // Motto
        
        public string ImageUrl { get; set; } // Takım Resmi

        public string CaptainName { get; set; }
        public string CaptainRank { get; set; }

        public string MissionName { get; set; }
        
        public int MissionDifficulty { get; set; } // 1-5 arası zorluk (kafatası ikonu için)

        public List<Astronaut> Crew { get; set; }
    }
}
