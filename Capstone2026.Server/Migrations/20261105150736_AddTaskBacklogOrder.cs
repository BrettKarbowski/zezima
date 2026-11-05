using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone2026.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskBacklogOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BacklogOrder",
                table: "Tasks",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BacklogOrder",
                table: "Tasks");
        }
    }
}
