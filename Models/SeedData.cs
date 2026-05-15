using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;

namespace WNBAFantasy.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new AppDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>()))
            {
                // Look for any players.
                if (context.Players.Any())
                {
                    return;   // DB has been seeded
                }

                context.Players.AddRange(
                    new Player
                    {
                        PlayerName = "A'ja Wilson",
                        Position = "Forward",
                        WNBATeam = "Las Vegas Aces",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Breanna Stewart",
                        Position = "Forward",
                        WNBATeam = "Seattle Storm",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Sabrina Ionescu",
                        Position = "Guard",
                        WNBATeam = "New York Liberty",
                        FantasyTeam = null,
                        InjuryStatus = "Injured",
                        IsFreeAgent = true
                    },
                    new Player 
                    {
                        PlayerName = "Paige Bueckers",
                        Position = "Guard",
                        WNBATeam = "Dallas Wings",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Jonquel Jones",
                        Position = "Center",
                        WNBATeam = "Connecticut Sun",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Arike Ogunbowale",
                        Position = "Guard",
                        WNBATeam = "Dallas Wings",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player 
                    {
                        PlayerName = "Caitlin Clark",
                        Position = "Guard",
                        WNBATeam = "Indiana Fever",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player 
                    {
                        PlayerName = "Angel Reese",
                        Position = "Forward",
                        WNBATeam = "Atlanta Dream",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Skylar Diggins-Smith",
                        Position = "Guard",
                        WNBATeam = "Chicago Sky",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Kelsey Plum",
                        Position = "Guard",
                        WNBATeam = "Los Angeles Sparks",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Naphessa Collier",
                        Position = "Forward",
                        WNBATeam = "Minnesota Lynx",
                        FantasyTeam = null,
                        InjuryStatus = "Injured",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Rhyne Howard",
                        Position = "Guard",
                        WNBATeam = "Atlanta Dream",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Chelsea Gray",
                        Position = "Guard",
                        WNBATeam = "Las Vegas Aces",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Alyssa Thomas",
                        Position = "Forward",
                        WNBATeam = "Phoenix Mercury",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player
                    {
                        PlayerName = "Aneesah Morrow",
                        Position = "Forward",
                        WNBATeam = "Connecticut Sun",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    },
                    new Player 
                    {
                        PlayerName = "Flau'jae Johnson",
                        Position = "Guard",
                        WNBATeam = "Seattle Storm",
                        FantasyTeam = null,
                        InjuryStatus = "Healthy",
                        IsFreeAgent = true
                    }
                );
                context.SaveChanges();
            }
        }
    }
}