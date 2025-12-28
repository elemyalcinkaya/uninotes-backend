using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Uninotes_backend.Migrations
{
    /// <inheritdoc />
    public partial class AddClassLevelAndSemesterToNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClassLevel",
                table: "Notes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Semester",
                table: "Notes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClassLevel",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "Semester",
                table: "Notes");
        }
    }
}
