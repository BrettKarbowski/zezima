using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone2026.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddSprintGoalToBoard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SprintGoal",
                table: "Boards",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SprintGoal",
                table: "Boards");
        }
    }
}
