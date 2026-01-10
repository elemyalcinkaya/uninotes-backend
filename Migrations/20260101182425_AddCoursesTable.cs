using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Uninotes_backend.Migrations
{
    /// <inheritdoc />
    public partial class AddCoursesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CourseName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ClassLevel = table.Column<int>(type: "int", nullable: false),
                    Semester = table.Column<int>(type: "int", nullable: false),
                    IsElective = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "ClassLevel", "CourseCode", "CourseName", "CreatedAt", "IsElective", "Semester" },
                values: new object[,]
                {
                    { 1, 1, "COM1001", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 2, 1, "COM1013", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 3, 1, "PHY0101", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 4, 1, "PHY0151", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 5, 1, "MTH0141", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 6, 1, "TUR101", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 7, 1, "HIS101", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 8, 1, "OUL101", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 9, 1, "ENG101", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 10, 1, "GENELSOSSEC", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 11, 1, "COM1002", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 12, 1, "PHY0102", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 13, 1, "PHY0152", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 14, 1, "MTH0142", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 15, 1, "MTH0120", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 16, 1, "TUR102", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 17, 1, "HIS102", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 18, 1, "OUL102", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 19, 1, "ENG102", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 20, 2, "COM2039", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 21, 2, "COM2043", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 22, 2, "COM2067", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 23, 2, "COM2077", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 24, 2, "ENG201", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 25, 2, "COMTE02", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 26, 2, "UNVSEC", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 27, 2, "COM2501", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 28, 2, "COM2537", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 29, 2, "COM2553", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 30, 2, "COM2044", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 31, 2, "COM2058", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 32, 2, "STA250", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 33, 2, "MTH0210", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 34, 2, "ENG202", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 35, 2, "COM2502", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 36, 2, "COM2534", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 37, 2, "COM2536", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 38, 2, "PEN218", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 39, 3, "COM3025", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 40, 3, "COM3035", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 41, 3, "COM3067", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 42, 3, "COM3071", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 43, 3, "SCS301", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 44, 3, "COMTE03", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 45, 3, "COM3537", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 46, 3, "COM3533", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 47, 3, "COM3549", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 48, 3, "COM3551", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 49, 3, "COM3557", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 50, 3, "EEE317", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 51, 3, "ENE355", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 52, 3, "COM3032", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 53, 3, "COM3064", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 54, 3, "COM3068", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 55, 3, "COM3076", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 56, 3, "COM3072", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 57, 3, "PPL302", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 58, 3, "COM3536", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 59, 3, "COM3542", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 60, 3, "COM3548", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 61, 3, "COM3576", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 62, 3, "COM3596", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 63, 4, "COM4061", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 64, 4, "COM4099", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 1 },
                    { 65, 4, "COMTE04", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 66, 4, "COM4501", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 67, 4, "COM4503", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 68, 4, "COM4505", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 69, 4, "COM4507", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 70, 4, "COM4509", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 71, 4, "COM4511", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 72, 4, "COM4513", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 73, 4, "COM4521", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 74, 4, "COM4523", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 75, 4, "COM4525", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 76, 4, "COM4527", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 77, 4, "COM4529", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 78, 4, "COM4531", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 79, 4, "COM4533", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 80, 4, "COM4535", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 81, 4, "COM4537", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 82, 4, "COM4062", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 2 },
                    { 83, 4, "COM4502", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_CourseCode",
                table: "Courses",
                column: "CourseCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
