using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Uninotes_backend.Migrations
{
    /// <inheritdoc />
    public partial class AddIsSharedToNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsShared",
                table: "Notes",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsShared",
                table: "Notes");
        }
    }
}
