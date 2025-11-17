using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class AddConvocatoriaTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Convocatorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Vacancies = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequirementsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActividadesDesarrollarJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequisitosVacanteJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasosPostulacionJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Modality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModalidadVinculacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RemuneracionEconomica = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PerfilProfesionalRequerido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModalidadTrabajo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgramaRequerido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoPostulacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnlacePostulacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PerfilVacante = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Urgency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyLogo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Featured = table.Column<bool>(type: "bit", nullable: false),
                    ApplicationCount = table.Column<int>(type: "int", nullable: false),
                    SuccessRate = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Convocatorias", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Convocatorias");
        }
    }
}
