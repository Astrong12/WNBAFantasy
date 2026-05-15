using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WNBAFantasy.Models;
using System.Linq;


namespace WNBAFantasy.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public int TotalPlayers { get; set; }
    public int TotalTeams { get; set; }
    public int FreeAgents { get; set; }

    public FantasyTeam? TopTeam { get; set; }
    public Player? TopPlayer { get; set; }
    public List<FantasyTeam> TopTeams { get; set; } = new();

    public void OnGet()
    {
        TotalPlayers = _context.Players.Count();

        TotalTeams = _context.FantasyTeams.Count();

        FreeAgents = _context.Players.Count(
            p => p.IsFreeAgent
        );

        TopPlayer = _context.Players
            .OrderByDescending(
                p => p.FantasyPoints
            ).FirstOrDefault();

        TopTeams = _context.FantasyTeams
            .OrderByDescending(
                t => t.TotalFantasyScore
            ).Take(5)
            .ToList();
    }
}