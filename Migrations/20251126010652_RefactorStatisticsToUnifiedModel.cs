using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class RefactorStatisticsToUnifiedModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Eliminar tablas antiguas
            migrationBuilder.DropTable(
                name: "CallStatistics");

            migrationBuilder.DropTable(
                name: "EmployabilityStatistics");

            // Eliminar tabla Statistics antigua completamente
            migrationBuilder.DropTable(
                name: "Statistics");

            // Crear nueva tabla Statistics con estructura unificada
            migrationBuilder.CreateTable(
                name: "Statistics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statistics", x => x.Id);
                });

            // Crear índice único para Type + Key
            migrationBuilder.CreateIndex(
                name: "IX_Statistics_Type_Key",
                table: "Statistics",
                columns: new[] { "Type", "Key" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Eliminar nueva tabla Statistics
            migrationBuilder.DropTable(
                name: "Statistics");

            // Recrear tablas antiguas para rollback
            migrationBuilder.CreateTable(
                name: "Statistics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    EmpresasAliadas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TasaExito = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstudiantesAnio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VinculacionLaboral = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statistics", x => x.Id);
                });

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

            migrationBuilder.CreateTable(
                name: "EmployabilityStatistics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Empleabilidad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpresasAliadas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstudiantesEnPracticas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SatisfaccionPromedio = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployabilityStatistics", x => x.Id);
                });
        }
    }
}
