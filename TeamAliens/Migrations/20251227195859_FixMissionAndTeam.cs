using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeamAliens.Migrations
{
    /// <inheritdoc />
    public partial class FixMissionAndTeam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Missions_Users_CaptainId",
                table: "Missions");

            migrationBuilder.DropColumn(
                name: "TeamName",
                table: "Missions");

            migrationBuilder.AddForeignKey(
                name: "FK_Missions_Captains_CaptainId",
                table: "Missions",
                column: "CaptainId",
                principalTable: "Captains",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Missions_Captains_CaptainId",
                table: "Missions");

            migrationBuilder.AddColumn<string>(
                name: "TeamName",
                table: "Missions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Missions_Users_CaptainId",
                table: "Missions",
                column: "CaptainId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
