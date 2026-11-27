using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestFlow.Migrations
{
    /// <inheritdoc />
    public partial class AddSuiteProjectRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TestSuites_ProjectId",
                table: "TestSuites",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestSuites_Projects_ProjectId",
                table: "TestSuites",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestSuites_Projects_ProjectId",
                table: "TestSuites");

            migrationBuilder.DropIndex(
                name: "IX_TestSuites_ProjectId",
                table: "TestSuites");
        }
    }
}
