using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class AddFacultyToProgramaRequerido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FacultyId",
                table: "ProgramasRequeridos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ProgramasRequeridos_FacultyId",
                table: "ProgramasRequeridos",
                column: "FacultyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgramasRequeridos_Faculties_FacultyId",
                table: "ProgramasRequeridos",
                column: "FacultyId",
                principalTable: "Faculties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProgramasRequeridos_Faculties_FacultyId",
                table: "ProgramasRequeridos");

            migrationBuilder.DropIndex(
                name: "IX_ProgramasRequeridos_FacultyId",
                table: "ProgramasRequeridos");

            migrationBuilder.DropColumn(
                name: "FacultyId",
                table: "ProgramasRequeridos");
        }
    }
}
