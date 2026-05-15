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
    public class IndexModel : PageModel
    {
        private readonly WNBAFantasy.Models.AppDbContext _context;

        public IndexModel(WNBAFantasy.Models.AppDbContext context)
        {
            _context = context;
        }

        public IList<FantasyTeam> FantasyTeam { get;set; } = default!;

        public async Task OnGetAsync()
        {
            FantasyTeam = await _context.FantasyTeams.Include(ft => ft.Players).ToListAsync();
        }
    }
}
