using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WNBAFantasy.Models;

namespace WNBAFantasy.Pages.FreeAgents
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Player> FreeAgents { get; set; }

        public async Task OnGetAsync()
        {
            FreeAgents = await _context.Players
                .Where(p => p.IsFreeAgent)
                .ToListAsync();
        }
    }
}