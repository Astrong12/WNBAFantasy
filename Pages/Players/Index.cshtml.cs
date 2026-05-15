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
    public class IndexModel : PageModel
    {
        private readonly WNBAFantasy.Models.AppDbContext _context;

        public IndexModel(WNBAFantasy.Models.AppDbContext context)
        {
            _context = context;
        }

        public IList<Player> Player { get;set; } = new List<Player>();
        [BindProperty(SupportsGet = true)]
        public string? CurrentSearch { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? CurrentSort { get; set; }
        public int PageNum { get; set; }
        public int TotalPages { get; set; }

      public async Task OnGetAsync(string currentSearch, string currentSort, int pageNum = 1)
        {
            CurrentSearch = currentSearch;
            CurrentSort = currentSort;
            PageNum = pageNum;

            IQueryable<Player> query = _context.Players
                .Include(p => p.FantasyTeam);

            if (!string.IsNullOrEmpty(currentSearch))
            {
                query = query.Where(p =>
                    p.PlayerName.ToUpper().Contains(currentSearch.ToUpper()));
            }

            switch (currentSort)
            {
                case "first_asc":
                    query = query.OrderBy(p => p.PlayerName);
                    break;

                case "first_desc":
                    query = query.OrderByDescending(p => p.PlayerName);
                    break;

                case "fantasy_asc":
                    query = query.OrderBy(p => p.FantasyPoints);
                    break;

                case "fantasy_desc":
                    query = query.OrderByDescending(p => p.FantasyPoints);
                    break;

                default:
                    query = query.OrderBy(p => p.PlayerName);
                    break;
            }

            int pageSize = 10;

            TotalPages = (int)Math.Ceiling(query.Count() / (double)pageSize);

            Player = await query
                .Skip((PageNum - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
