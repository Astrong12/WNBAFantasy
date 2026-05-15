using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WNBAFantasy.Models;

namespace WNBAFantasy.Pages.FantasyTeams
{
    public class DeleteModel : PageModel
    {
        private readonly WNBAFantasy.Models.AppDbContext _context;

        public DeleteModel(WNBAFantasy.Models.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public FantasyTeam FantasyTeam { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fantasyteam = await _context.FantasyTeams.FirstOrDefaultAsync(m => m.FantasyTeamID == id);

            if (fantasyteam is not null)
            {
                FantasyTeam = fantasyteam;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fantasyteam = await _context.FantasyTeams.FindAsync(id);
            if (fantasyteam != null)
            {
                FantasyTeam = fantasyteam;
                
                var players = _context.Players.Where(p => p.FantasyTeamID == FantasyTeam.FantasyTeamID).ToList();

                foreach (var player in players)
                {
                    player.FantasyTeamID = null;
                    player.IsFreeAgent = true;
                }

                _context.FantasyTeams.Remove(FantasyTeam);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
