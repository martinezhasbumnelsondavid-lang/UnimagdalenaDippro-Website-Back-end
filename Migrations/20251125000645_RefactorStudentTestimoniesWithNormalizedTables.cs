using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class RefactorStudentTestimoniesWithNormalizedTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Achievements",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "Company",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "CompanyWebsite",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "GalleryImages",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "LinkedinUrl",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "ProfileImageUrl",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "Program",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "Recommendations",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "VideoThumbnailUrl",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "VideoUrl",
                table: "StudentTestimonies");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "StudentTestimonies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProgramaRequeridoId",
                table: "StudentTestimonies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StudentId",
                table: "StudentTestimonies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TestimonyCompanyId",
                table: "StudentTestimonies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "StudentTestimonies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TestimonyCompanies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CompanyWebsite = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestimonyCompanies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LinkedinUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentTestimonyAchievements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentTestimonyId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTestimonyAchievements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentTestimonyAchievements_StudentTestimonies_StudentTestimonyId",
                        column: x => x.StudentTestimonyId,
                        principalTable: "StudentTestimonies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentTestimonyGalleryImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentTestimonyId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTestimonyGalleryImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentTestimonyGalleryImages_StudentTestimonies_StudentTestimonyId",
                        column: x => x.StudentTestimonyId,
                        principalTable: "StudentTestimonies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentTestimonyRecommendations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentTestimonyId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTestimonyRecommendations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentTestimonyRecommendations_StudentTestimonies_StudentTestimonyId",
                        column: x => x.StudentTestimonyId,
                        principalTable: "StudentTestimonies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentTestimonyVideos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentTestimonyId = table.Column<int>(type: "int", nullable: false),
                    VideoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    VideoThumbnailUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTestimonyVideos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentTestimonyVideos_StudentTestimonies_StudentTestimonyId",
                        column: x => x.StudentTestimonyId,
                        principalTable: "StudentTestimonies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Crear registros por defecto si no existen
            migrationBuilder.Sql(@"
                -- Crear un ProgramaRequerido por defecto si no existe ninguno
                IF NOT EXISTS (SELECT TOP 1 1 FROM ProgramasRequeridos)
                BEGIN
                    DECLARE @DefaultFacultyId INT;
                    SELECT TOP 1 @DefaultFacultyId = Id FROM Faculties ORDER BY Id;
                    IF @DefaultFacultyId IS NULL
                    BEGIN
                        INSERT INTO Faculties (Name) VALUES ('Facultad General');
                        SET @DefaultFacultyId = SCOPE_IDENTITY();
                    END
                    INSERT INTO ProgramasRequeridos (Name, FacultyId, CreatedAt) 
                    VALUES ('Programa General', @DefaultFacultyId, GETUTCDATE());
                END

                -- Crear un Student por defecto
                IF NOT EXISTS (SELECT TOP 1 1 FROM Students)
                BEGIN
                    INSERT INTO Students (FirstName, LastName, CreatedAt) 
                    VALUES ('Estudiante', 'General', GETUTCDATE());
                END

                -- Crear un TestimonyCompany por defecto
                IF NOT EXISTS (SELECT TOP 1 1 FROM TestimonyCompanies)
                BEGIN
                    INSERT INTO TestimonyCompanies (Name, CreatedAt) 
                    VALUES ('Empresa General', GETUTCDATE());
                END

                -- Actualizar registros existentes con valores por defecto
                UPDATE StudentTestimonies
                SET 
                    ProgramaRequeridoId = (SELECT TOP 1 Id FROM ProgramasRequeridos ORDER BY Id),
                    StudentId = (SELECT TOP 1 Id FROM Students ORDER BY Id),
                    TestimonyCompanyId = (SELECT TOP 1 Id FROM TestimonyCompanies ORDER BY Id),
                    CreatedAt = GETUTCDATE()
                WHERE ProgramaRequeridoId IS NULL OR StudentId IS NULL OR TestimonyCompanyId IS NULL;
            ");

            // Hacer las columnas NOT NULL ahora que tienen valores
            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "StudentTestimonies",
                type: "datetime2",
                nullable: false,
                defaultValue: DateTime.UtcNow);

            migrationBuilder.AlterColumn<int>(
                name: "ProgramaRequeridoId",
                table: "StudentTestimonies",
                type: "int",
                nullable: false);

            migrationBuilder.AlterColumn<int>(
                name: "StudentId",
                table: "StudentTestimonies",
                type: "int",
                nullable: false);

            migrationBuilder.AlterColumn<int>(
                name: "TestimonyCompanyId",
                table: "StudentTestimonies",
                type: "int",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_StudentTestimonies_ProgramaRequeridoId",
                table: "StudentTestimonies",
                column: "ProgramaRequeridoId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTestimonies_StudentId",
                table: "StudentTestimonies",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTestimonies_TestimonyCompanyId",
                table: "StudentTestimonies",
                column: "TestimonyCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTestimonyAchievements_StudentTestimonyId",
                table: "StudentTestimonyAchievements",
                column: "StudentTestimonyId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTestimonyGalleryImages_StudentTestimonyId",
                table: "StudentTestimonyGalleryImages",
                column: "StudentTestimonyId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTestimonyRecommendations_StudentTestimonyId",
                table: "StudentTestimonyRecommendations",
                column: "StudentTestimonyId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTestimonyVideos_StudentTestimonyId",
                table: "StudentTestimonyVideos",
                column: "StudentTestimonyId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentTestimonies_ProgramasRequeridos_ProgramaRequeridoId",
                table: "StudentTestimonies",
                column: "ProgramaRequeridoId",
                principalTable: "ProgramasRequeridos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentTestimonies_Students_StudentId",
                table: "StudentTestimonies",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentTestimonies_TestimonyCompanies_TestimonyCompanyId",
                table: "StudentTestimonies",
                column: "TestimonyCompanyId",
                principalTable: "TestimonyCompanies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentTestimonies_ProgramasRequeridos_ProgramaRequeridoId",
                table: "StudentTestimonies");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentTestimonies_Students_StudentId",
                table: "StudentTestimonies");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentTestimonies_TestimonyCompanies_TestimonyCompanyId",
                table: "StudentTestimonies");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "StudentTestimonyAchievements");

            migrationBuilder.DropTable(
                name: "StudentTestimonyGalleryImages");

            migrationBuilder.DropTable(
                name: "StudentTestimonyRecommendations");

            migrationBuilder.DropTable(
                name: "StudentTestimonyVideos");

            migrationBuilder.DropTable(
                name: "TestimonyCompanies");

            migrationBuilder.DropIndex(
                name: "IX_StudentTestimonies_ProgramaRequeridoId",
                table: "StudentTestimonies");

            migrationBuilder.DropIndex(
                name: "IX_StudentTestimonies_StudentId",
                table: "StudentTestimonies");

            migrationBuilder.DropIndex(
                name: "IX_StudentTestimonies_TestimonyCompanyId",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "ProgramaRequeridoId",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "TestimonyCompanyId",
                table: "StudentTestimonies");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "StudentTestimonies");

            migrationBuilder.AddColumn<string>(
                name: "Achievements",
                table: "StudentTestimonies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Company",
                table: "StudentTestimonies",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompanyWebsite",
                table: "StudentTestimonies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "StudentTestimonies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GalleryImages",
                table: "StudentTestimonies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LinkedinUrl",
                table: "StudentTestimonies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "StudentTestimonies",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "StudentTestimonies",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProfileImageUrl",
                table: "StudentTestimonies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Program",
                table: "StudentTestimonies",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Recommendations",
                table: "StudentTestimonies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VideoThumbnailUrl",
                table: "StudentTestimonies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VideoUrl",
                table: "StudentTestimonies",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
