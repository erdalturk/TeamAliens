namespace TeamAliens.ViewModels
{
    public class AstronautProfileVM
    {
        public string FullName { get; set; }
        public string Profession { get; set; }
        public int AbilityScore { get; set; }
        public string TeamName { get; set; } = "Not Assigned";
        public string CurrentMission { get; set; } = "No Active Mission";   
        public string CaptainName { get; set; } = "Unknown";
    }
}
