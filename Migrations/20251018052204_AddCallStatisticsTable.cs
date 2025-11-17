using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class AddCallStatisticsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CallStatistics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ConvocatoriasActivas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpresasAliadas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstudiantesEnPractica = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CallStatistics", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CallStatistics");
        }
    }
}
