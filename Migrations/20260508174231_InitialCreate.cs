using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WNBAFantasy.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FantasyTeams",
                columns: table => new
                {
                    FantasyTeamID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TeamName = table.Column<string>(type: "TEXT", nullable: false),
                    OwnerName = table.Column<string>(type: "TEXT", nullable: false),
                    WeeklyScore = table.Column<double>(type: "REAL", nullable: false),
                    TotalFantasyScore = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FantasyTeams", x => x.FantasyTeamID);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    PlayerID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerName = table.Column<string>(type: "TEXT", nullable: false),
                    WNBATeam = table.Column<string>(type: "TEXT", nullable: false),
                    Position = table.Column<string>(type: "TEXT", nullable: false),
                    PointsPerGame = table.Column<double>(type: "REAL", nullable: false),
                    ReboundsPerGame = table.Column<double>(type: "REAL", nullable: false),
                    AssistsPerGame = table.Column<double>(type: "REAL", nullable: false),
                    StealsPerGame = table.Column<double>(type: "REAL", nullable: false),
                    FantasyPoints = table.Column<double>(type: "REAL", nullable: false),
                    InjuryStatus = table.Column<string>(type: "TEXT", nullable: false),
                    IsFreeAgent = table.Column<bool>(type: "INTEGER", nullable: false),
                    FantasyTeamID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.PlayerID);
                    table.ForeignKey(
                        name: "FK_Players_FantasyTeams_FantasyTeamID",
                        column: x => x.FantasyTeamID,
                        principalTable: "FantasyTeams",
                        principalColumn: "FantasyTeamID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Players_FantasyTeamID",
                table: "Players",
                column: "FantasyTeamID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Players");

            migrationBuilder.DropTable(
                name: "FantasyTeams");
        }
    }
}
