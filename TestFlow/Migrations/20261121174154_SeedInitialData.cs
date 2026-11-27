using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestFlow.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[] { 10, new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Initial seed project for TestFlow", "Smoke Test Project" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
