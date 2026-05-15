using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WNBAFantasy.Models;

namespace WNBAFantasy.Pages.FantasyTeams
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
            return Page();
        }

        [BindProperty]
        public FantasyTeam FantasyTeam { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.FantasyTeams.Add(FantasyTeam);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
