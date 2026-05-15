using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WNBAFantasy.Models;

namespace WNBAFantasy.Pages.FantasyTeams
{
    public class EditModel : PageModel
    {
        private readonly WNBAFantasy.Models.AppDbContext _context;

        public EditModel(WNBAFantasy.Models.AppDbContext context)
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

            var fantasyteam =  await _context.FantasyTeams.FirstOrDefaultAsync(m => m.FantasyTeamID == id);
            if (fantasyteam == null)
            {
                return NotFound();
            }
            FantasyTeam = fantasyteam;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(FantasyTeam).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FantasyTeamExists(FantasyTeam.FantasyTeamID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool FantasyTeamExists(int id)
        {
            return _context.FantasyTeams.Any(e => e.FantasyTeamID == id);
        }
    }
}
