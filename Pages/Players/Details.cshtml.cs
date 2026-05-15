using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WNBAFantasy.Models;

namespace WNBAFantasy.Pages.Players
{
    public class DetailsModel : PageModel
    {
        private readonly WNBAFantasy.Models.AppDbContext _context;

        public DetailsModel(WNBAFantasy.Models.AppDbContext context)
        {
            _context = context;
        }

        public Player Player { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var player = await _context.Players.FirstOrDefaultAsync(m => m.PlayerID == id);

            if (player is not null)
            {
                Player = player;

                return Page();
            }

            return NotFound();
        }
    }
}
