namespace WNBAFantasy.Models;

public class FantasyTeam
{
    public int FantasyTeamID { get; set; }
    public string TeamName { get; set; }
    public string OwnerName { get; set; }
    public double WeeklyScore { get; set; }
    public double TotalFantasyScore { get; set; }
    public List<Player>? Players { get; set; }
}
