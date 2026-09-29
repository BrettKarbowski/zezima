using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone2026.Server.Migrations
{
    /// <inheritdoc />
    public partial class RenameBacklogToBacklogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Backlog_Projects_ProjectId",
                table: "Backlog");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Backlog_BacklogId",
                table: "Tasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Backlog",
                table: "Backlog");

            migrationBuilder.RenameTable(
                name: "Backlog",
                newName: "Backlogs");

            migrationBuilder.RenameIndex(
                name: "IX_Backlog_ProjectId",
                table: "Backlogs",
                newName: "IX_Backlogs_ProjectId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Backlogs",
                table: "Backlogs",
                column: "BacklogId");

            migrationBuilder.AddForeignKey(
                name: "FK_Backlogs_Projects_ProjectId",
                table: "Backlogs",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "ProjectId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Backlogs_BacklogId",
                table: "Tasks",
                column: "BacklogId",
                principalTable: "Backlogs",
                principalColumn: "BacklogId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Backlogs_Projects_ProjectId",
                table: "Backlogs");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Backlogs_BacklogId",
                table: "Tasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Backlogs",
                table: "Backlogs");

            migrationBuilder.RenameTable(
                name: "Backlogs",
                newName: "Backlog");

            migrationBuilder.RenameIndex(
                name: "IX_Backlogs_ProjectId",
                table: "Backlog",
                newName: "IX_Backlog_ProjectId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Backlog",
                table: "Backlog",
                column: "BacklogId");

            migrationBuilder.AddForeignKey(
                name: "FK_Backlog_Projects_ProjectId",
                table: "Backlog",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "ProjectId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Backlog_BacklogId",
                table: "Tasks",
                column: "BacklogId",
                principalTable: "Backlog",
                principalColumn: "BacklogId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
