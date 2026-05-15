namespace WNBAFantasy.Models
{
    public class Player
    {
        public int PlayerID { get; set; }
        public string PlayerName { get; set; }
        public string WNBATeam { get; set; }
        public string Position { get; set; }
        public double PointsPerGame { get; set; }
        public double ReboundsPerGame { get; set; }
        public double AssistsPerGame { get; set; }
        public double StealsPerGame { get; set; }
        public double FantasyPoints { get; set; }
        public string InjuryStatus { get; set; }
        public bool IsFreeAgent { get; set; }
        public int? FantasyTeamID { get; set; }
        public FantasyTeam? FantasyTeam { get; set; }
        public double ThreePointersMade { get; set; }
        public double BlocksPerGame { get; set; }
    }
}
