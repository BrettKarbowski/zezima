using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Capstone2026.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddSprintReportMetrics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AddedTaskCount",
                table: "Boards",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CompletedTaskCount",
                table: "Boards",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "CompletionRate",
                table: "Boards",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "InProgressTaskCount",
                table: "Boards",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InReviewTaskCount",
                table: "Boards",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlannedTaskCount",
                table: "Boards",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RemovedTaskCount",
                table: "Boards",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReportGeneratedAt",
                table: "Boards",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ToDoTaskCount",
                table: "Boards",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SprintSnapshots",
                columns: table => new
                {
                    SprintSnapshotId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BoardId = table.Column<int>(type: "integer", nullable: false),
                    SnapshotDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TotalTaskCount = table.Column<int>(type: "integer", nullable: false),
                    CompletedTaskCount = table.Column<int>(type: "integer", nullable: false),
                    ToDoTaskCount = table.Column<int>(type: "integer", nullable: false),
                    InProgressTaskCount = table.Column<int>(type: "integer", nullable: false),
                    InReviewTaskCount = table.Column<int>(type: "integer", nullable: false),
                    RemainingTaskCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SprintSnapshots", x => x.SprintSnapshotId);
                    table.ForeignKey(
                        name: "FK_SprintSnapshots_Boards_BoardId",
                        column: x => x.BoardId,
                        principalTable: "Boards",
                        principalColumn: "BoardId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SprintSnapshots_BoardId",
                table: "SprintSnapshots",
                column: "BoardId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SprintSnapshots");

            migrationBuilder.DropColumn(
                name: "AddedTaskCount",
                table: "Boards");

            migrationBuilder.DropColumn(
                name: "CompletedTaskCount",
                table: "Boards");

            migrationBuilder.DropColumn(
                name: "CompletionRate",
                table: "Boards");

            migrationBuilder.DropColumn(
                name: "InProgressTaskCount",
                table: "Boards");

            migrationBuilder.DropColumn(
                name: "InReviewTaskCount",
                table: "Boards");

            migrationBuilder.DropColumn(
                name: "PlannedTaskCount",
                table: "Boards");

            migrationBuilder.DropColumn(
                name: "RemovedTaskCount",
                table: "Boards");

            migrationBuilder.DropColumn(
                name: "ReportGeneratedAt",
                table: "Boards");

            migrationBuilder.DropColumn(
                name: "ToDoTaskCount",
                table: "Boards");
        }
    }
}
