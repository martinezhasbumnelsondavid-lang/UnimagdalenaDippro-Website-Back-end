using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployabilityStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployabilityStatistics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    EmpresasAliadas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Empleabilidad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstudiantesEnPracticas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SatisfaccionPromedio = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployabilityStatistics", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployabilityStatistics");
        }
    }
}
