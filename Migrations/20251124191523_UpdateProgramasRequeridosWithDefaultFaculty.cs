using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProgramasRequeridosWithDefaultFaculty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Si no hay facultades, crear una por defecto
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT TOP 1 1 FROM Faculties)
                BEGIN
                    INSERT INTO Faculties (Name) VALUES ('Facultad General');
                END
            ");

            // Actualizar todos los ProgramasRequeridos que tengan FacultyId = 0
            // asignándoles la primera facultad disponible
            migrationBuilder.Sql(@"
                UPDATE ProgramasRequeridos
                SET FacultyId = (SELECT TOP 1 Id FROM Faculties ORDER BY Id)
                WHERE FacultyId = 0 OR FacultyId IS NULL
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
