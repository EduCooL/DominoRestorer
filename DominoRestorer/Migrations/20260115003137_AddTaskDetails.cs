using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DominoRestorer.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReferenceSolution",
                table: "TestTasks");

            migrationBuilder.DropColumn(
                name: "ValidationMethod",
                table: "TestTasks");

            migrationBuilder.RenameColumn(
                name: "ExpectedResult",
                table: "TestTasks",
                newName: "OutputRequirements");

            migrationBuilder.AddColumn<string>(
                name: "InputRequirements",
                table: "TestTasks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InputRequirements",
                table: "TestTasks");

            migrationBuilder.RenameColumn(
                name: "OutputRequirements",
                table: "TestTasks",
                newName: "ExpectedResult");

            migrationBuilder.AddColumn<string>(
                name: "ReferenceSolution",
                table: "TestTasks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ValidationMethod",
                table: "TestTasks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
