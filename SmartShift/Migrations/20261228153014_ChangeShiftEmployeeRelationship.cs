using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SmartShift.Migrations
{
    /// <inheritdoc />
    public partial class ChangeShiftEmployeeRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shifts_Employees_EmployeeId",
                schema: "public",
                table: "Shifts");

            migrationBuilder.DropIndex(
                name: "IX_Shifts_EmployeeId",
                schema: "public",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                schema: "public",
                table: "Shifts");

            migrationBuilder.CreateTable(
                name: "ShiftEntries",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ShiftId = table.Column<int>(type: "integer", nullable: false),
                    EmployeeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShiftEntries_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "public",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShiftEntries_Shifts_ShiftId",
                        column: x => x.ShiftId,
                        principalSchema: "public",
                        principalTable: "Shifts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShiftEntries_EmployeeId",
                schema: "public",
                table: "ShiftEntries",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftEntries_ShiftId_EmployeeId",
                schema: "public",
                table: "ShiftEntries",
                columns: new[] { "ShiftId", "EmployeeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShiftEntries",
                schema: "public");

            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                schema: "public",
                table: "Shifts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_EmployeeId",
                schema: "public",
                table: "Shifts",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shifts_Employees_EmployeeId",
                schema: "public",
                table: "Shifts",
                column: "EmployeeId",
                principalSchema: "public",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
