using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartShift.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSmartShiftModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.RenameTable(
                name: "Shifts",
                newName: "Shifts",
                newSchema: "public");

            migrationBuilder.RenameTable(
                name: "Positions",
                newName: "Positions",
                newSchema: "public");

            migrationBuilder.RenameTable(
                name: "Employees",
                newName: "Employees",
                newSchema: "public");

            migrationBuilder.RenameTable(
                name: "Availabilities",
                newName: "Availabilities",
                newSchema: "public");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Shifts",
                schema: "public",
                newName: "Shifts");

            migrationBuilder.RenameTable(
                name: "Positions",
                schema: "public",
                newName: "Positions");

            migrationBuilder.RenameTable(
                name: "Employees",
                schema: "public",
                newName: "Employees");

            migrationBuilder.RenameTable(
                name: "Availabilities",
                schema: "public",
                newName: "Availabilities");
        }
    }
}
