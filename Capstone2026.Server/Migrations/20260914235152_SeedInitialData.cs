using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Capstone2026.Server.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Priority",
                columns: new[] { "PriorityId", "PriorityName" },
                values: new object[,]
                {
                    { 1, "Low" },
                    { 2, "Medium" },
                    { 3, "High" },
                    { 4, "Critical" }
                });

            migrationBuilder.InsertData(
                table: "Project",
                columns: new[] { "ProjectID", "CreatedDate", "ProjectDescription", "ProjectName" },
                values: new object[] { 1, new DateTime(2026, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Development project for the Zezima application.", "Zezima Development" });

            migrationBuilder.InsertData(
                table: "TaskStatus",
                columns: new[] { "TaskStatusId", "TaskStatusName" },
                values: new object[,]
                {
                    { 1, "To Do" },
                    { 2, "In Progress" },
                    { 3, "In Review" },
                    { 4, "Done" }
                });

            migrationBuilder.InsertData(
                table: "Board",
                columns: new[] { "BoardId", "BoardName", "EndDate", "ProjectId", "StartDate", "Status" },
                values: new object[] { 1, "Main Board", null, 1, new DateTime(2026, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Board",
                keyColumn: "BoardId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Priority",
                keyColumn: "PriorityId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Priority",
                keyColumn: "PriorityId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Priority",
                keyColumn: "PriorityId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Priority",
                keyColumn: "PriorityId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TaskStatus",
                keyColumn: "TaskStatusId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TaskStatus",
                keyColumn: "TaskStatusId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TaskStatus",
                keyColumn: "TaskStatusId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TaskStatus",
                keyColumn: "TaskStatusId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Project",
                keyColumn: "ProjectID",
                keyValue: 1);
        }
    }
}
