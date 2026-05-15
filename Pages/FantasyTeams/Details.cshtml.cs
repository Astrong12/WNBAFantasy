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
    public class DetailsModel : PageModel
    {
        private readonly WNBAFantasy.Models.AppDbContext _context;

        public DetailsModel(WNBAFantasy.Models.AppDbContext context)
        {
            _context = context;
        }

        public FantasyTeam FantasyTeam { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var fantasyteam = await _context.FantasyTeams
                .Include(f => f.Players)
                .FirstOrDefaultAsync(m => m.FantasyTeamID == id);
            if (fantasyteam is not null)
            {
                FantasyTeam = fantasyteam;

                return Page();
            }

            return NotFound();
        }
    }
}
