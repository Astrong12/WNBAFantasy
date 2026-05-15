using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WNBAFantasy.Models;


namespace WNBAFantasy.Pages.Players
{
    public class CreateModel : PageModel
    {
        private readonly WNBAFantasy.Models.AppDbContext _context;

        public CreateModel(WNBAFantasy.Models.AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["FantasyTeamID"] = new SelectList(_context.FantasyTeams, "FantasyTeamID", "TeamName");
            return Page();
        }

        [BindProperty]
        public Player Player { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            if (Player.FantasyTeamID == null)
            {
                Player.IsFreeAgent = true;
            }
            else
            {
                Player.IsFreeAgent = false;
            }

            Player.FantasyPoints = 0;

            Player.FantasyPoints = 
            (Player.PointsPerGame * 1) + 
            (Player.ReboundsPerGame * 1) + 
            (Player.AssistsPerGame * 1) + 
            (Player.StealsPerGame * 2) + 
            (Player.BlocksPerGame * 2) + 
            (Player.ThreePointersMade * 1);

            _context.Players.Add(Player);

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
    }
}
