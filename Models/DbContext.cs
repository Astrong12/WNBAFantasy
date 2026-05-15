using Microsoft.EntityFrameworkCore;

namespace WNBAFantasy.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<FantasyTeam> FantasyTeams { get; set; }
        public DbSet<Player> Players { get; set; }
    }
}
