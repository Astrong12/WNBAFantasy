using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WNBAFantasy.Models;

namespace WNBAFantasy.Pages.Players
{
    public class EditModel : PageModel
    {
        private readonly WNBAFantasy.Models.AppDbContext _context;

        public EditModel(WNBAFantasy.Models.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Player Player { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var player =  await _context.Players.FirstOrDefaultAsync(m => m.PlayerID == id);
            if (player == null)
            {
                return NotFound();
            }
            Player = player;
           ViewData["FantasyTeamID"] = new SelectList(_context.FantasyTeams, "FantasyTeamID", "TeamName");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
       public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var playerToUpdate = await _context.Players.FindAsync(id);

                if (playerToUpdate == null)
                {
                    return NotFound();
                }

                playerToUpdate.PlayerName = Player.PlayerName;
                playerToUpdate.WNBATeam = Player.WNBATeam;
                playerToUpdate.Position = Player.Position;
                playerToUpdate.PointsPerGame = Player.PointsPerGame;
                playerToUpdate.ReboundsPerGame = Player.ReboundsPerGame;
                playerToUpdate.AssistsPerGame = Player.AssistsPerGame;
                playerToUpdate.StealsPerGame = Player.StealsPerGame;
                playerToUpdate.BlocksPerGame = Player.BlocksPerGame;
                playerToUpdate.ThreePointersMade = Player.ThreePointersMade;
                playerToUpdate.InjuryStatus = Player.InjuryStatus;
                playerToUpdate.FantasyTeamID = Player.FantasyTeamID;

                // free agent logic
                playerToUpdate.IsFreeAgent =
                    playerToUpdate.FantasyTeamID == null;

                // max team size
                if (playerToUpdate.FantasyTeamID != null)
                {
                    var teamPlayerCount = _context.Players.Count(
                        p => p.FantasyTeamID == playerToUpdate.FantasyTeamID
                        && p.PlayerID != playerToUpdate.PlayerID);

                    if (teamPlayerCount >= 10)
                    {
                        ModelState.AddModelError("", "This fantasy team already has the maximum number of players.");
                        return Page();
                    }
                }

                // calculate fantasy score automatically
                playerToUpdate.FantasyPoints =
                (playerToUpdate.PointsPerGame)
                + (playerToUpdate.ReboundsPerGame)
                + (playerToUpdate.AssistsPerGame)
                + (playerToUpdate.StealsPerGame * 2)
                + (playerToUpdate.BlocksPerGame * 2)
                + (playerToUpdate.ThreePointersMade);

                var teams = _context.FantasyTeams.Include(t => t.Players).ToList();
                foreach (var team in teams)
                {
                    var score = team.Players.Sum(p => p.FantasyPoints);
                    team.TotalFantasyScore = score;
                    team.WeeklyScore = score / 4;
                }

                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
        }

        private bool PlayerExists(int id)
        {
            return _context.Players.Any(e => e.PlayerID == id);
        }
    }
}
