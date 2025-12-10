using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class RefactorConvocatoriasWithCompaniesAndRelatedTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Crear la tabla Convocatorias si no existe
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Convocatorias')
                BEGIN
                    CREATE TABLE [Convocatorias] (
                        [Id] int NOT NULL IDENTITY,
                        [Title] nvarchar(300) NOT NULL,
                        [CompanyId] int NOT NULL,
                        [Type] nvarchar(100) NOT NULL,
                        [Status] nvarchar(50) NOT NULL,
                        [StartDate] datetime2 NOT NULL,
                        [EndDate] datetime2 NOT NULL,
                        [Location] nvarchar(200) NOT NULL,
                        [Vacancies] int NOT NULL,
                        [Description] nvarchar(max) NOT NULL,
                        [Modality] nvarchar(100) NOT NULL,
                        [Duration] nvarchar(100) NOT NULL,
                        [ModalidadVinculacion] nvarchar(100) NOT NULL,
                        [RemuneracionEconomica] nvarchar(200) NOT NULL,
                        [PerfilProfesionalRequerido] nvarchar(max) NOT NULL,
                        [ModalidadTrabajo] nvarchar(50) NOT NULL,
                        [TipoPostulacion] nvarchar(50) NOT NULL,
                        [EnlacePostulacion] nvarchar(500) NOT NULL,
                        [PerfilVacante] nvarchar(200) NOT NULL,
                        [Urgency] nvarchar(50) NOT NULL,
                        [Featured] bit NOT NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        [UpdatedAt] datetime2 NULL,
                        CONSTRAINT [PK_Convocatorias] PRIMARY KEY ([Id])
                    );
                END
            ");

            // Intentar eliminar columnas solo si existen (para evitar errores si la tabla es nueva)
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'ActividadesDesarrollarJson')
                BEGIN
                    DECLARE @var sysname;
                    SELECT @var = [d].[name]
                    FROM [sys].[default_constraints] [d]
                    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
                    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Convocatorias]') AND [c].[name] = N'ActividadesDesarrollarJson');
                    IF @var IS NOT NULL EXEC(N'ALTER TABLE [Convocatorias] DROP CONSTRAINT [' + @var + '];');
                    ALTER TABLE [Convocatorias] DROP COLUMN [ActividadesDesarrollarJson];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'ApplicationCount')
                BEGIN
                    ALTER TABLE [Convocatorias] DROP COLUMN [ApplicationCount];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'Company')
                BEGIN
                    ALTER TABLE [Convocatorias] DROP COLUMN [Company];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'CompanyLogo')
                BEGIN
                    ALTER TABLE [Convocatorias] DROP COLUMN [CompanyLogo];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'PasosPostulacionJson')
                BEGIN
                    ALTER TABLE [Convocatorias] DROP COLUMN [PasosPostulacionJson];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'ProgramaRequerido')
                BEGIN
                    ALTER TABLE [Convocatorias] DROP COLUMN [ProgramaRequerido];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'RequirementsJson')
                BEGIN
                    ALTER TABLE [Convocatorias] DROP COLUMN [RequirementsJson];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'RequisitosVacanteJson')
                BEGIN
                    ALTER TABLE [Convocatorias] DROP COLUMN [RequisitosVacanteJson];
                END
            ");

            // Renombrar SuccessRate a CompanyId solo si existe
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'SuccessRate')
                BEGIN
                    EXEC sp_rename '[Convocatorias].[SuccessRate]', 'CompanyId', 'COLUMN';
                END
            ");

            // Agregar CompanyId si no existe
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'CompanyId')
                BEGIN
                    ALTER TABLE [Convocatorias] ADD [CompanyId] int NOT NULL DEFAULT 0;
                END
            ");

            // Modificar columnas existentes
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'Urgency')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [Urgency] nvarchar(50) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'Type')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [Type] nvarchar(100) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'Title')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [Title] nvarchar(300) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'TipoPostulacion')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [TipoPostulacion] nvarchar(50) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'Status')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [Status] nvarchar(50) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'RemuneracionEconomica')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [RemuneracionEconomica] nvarchar(200) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'PerfilVacante')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [PerfilVacante] nvarchar(200) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'Modality')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [Modality] nvarchar(100) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'ModalidadVinculacion')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [ModalidadVinculacion] nvarchar(100) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'ModalidadTrabajo')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [ModalidadTrabajo] nvarchar(50) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'Location')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [Location] nvarchar(200) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'EnlacePostulacion')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [EnlacePostulacion] nvarchar(500) NOT NULL;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'Duration')
                BEGIN
                    ALTER TABLE [Convocatorias] ALTER COLUMN [Duration] nvarchar(100) NOT NULL;
                END
            ");

            // Agregar CreatedAt y UpdatedAt si no existen
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'CreatedAt')
                BEGIN
                    ALTER TABLE [Convocatorias] ADD [CreatedAt] datetime2 NOT NULL DEFAULT GETUTCDATE();
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Convocatorias' AND COLUMN_NAME = 'UpdatedAt')
                BEGIN
                    ALTER TABLE [Convocatorias] ADD [UpdatedAt] datetime2 NULL;
                END
            ");

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConvocatoriaActividades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConvocatoriaId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocatoriaActividades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocatoriaActividades_Convocatorias_ConvocatoriaId",
                        column: x => x.ConvocatoriaId,
                        principalTable: "Convocatorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConvocatoriaPasosPostulacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConvocatoriaId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocatoriaPasosPostulacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocatoriaPasosPostulacion_Convocatorias_ConvocatoriaId",
                        column: x => x.ConvocatoriaId,
                        principalTable: "Convocatorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConvocatoriaRequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConvocatoriaId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocatoriaRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocatoriaRequirements_Convocatorias_ConvocatoriaId",
                        column: x => x.ConvocatoriaId,
                        principalTable: "Convocatorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConvocatoriaRequisitosVacante",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConvocatoriaId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocatoriaRequisitosVacante", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocatoriaRequisitosVacante_Convocatorias_ConvocatoriaId",
                        column: x => x.ConvocatoriaId,
                        principalTable: "Convocatorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProgramasRequeridos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgramasRequeridos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConvocatoriaProgramasRequeridos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConvocatoriaId = table.Column<int>(type: "int", nullable: false),
                    ProgramaRequeridoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocatoriaProgramasRequeridos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocatoriaProgramasRequeridos_Convocatorias_ConvocatoriaId",
                        column: x => x.ConvocatoriaId,
                        principalTable: "Convocatorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConvocatoriaProgramasRequeridos_ProgramasRequeridos_ProgramaRequeridoId",
                        column: x => x.ProgramaRequeridoId,
                        principalTable: "ProgramasRequeridos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Convocatorias_CompanyId",
                table: "Convocatorias",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocatoriaActividades_ConvocatoriaId",
                table: "ConvocatoriaActividades",
                column: "ConvocatoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocatoriaPasosPostulacion_ConvocatoriaId",
                table: "ConvocatoriaPasosPostulacion",
                column: "ConvocatoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocatoriaProgramasRequeridos_ConvocatoriaId_ProgramaRequeridoId",
                table: "ConvocatoriaProgramasRequeridos",
                columns: new[] { "ConvocatoriaId", "ProgramaRequeridoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConvocatoriaProgramasRequeridos_ProgramaRequeridoId",
                table: "ConvocatoriaProgramasRequeridos",
                column: "ProgramaRequeridoId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocatoriaRequirements_ConvocatoriaId",
                table: "ConvocatoriaRequirements",
                column: "ConvocatoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocatoriaRequisitosVacante_ConvocatoriaId",
                table: "ConvocatoriaRequisitosVacante",
                column: "ConvocatoriaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Convocatorias_Companies_CompanyId",
                table: "Convocatorias",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Convocatorias_Companies_CompanyId",
                table: "Convocatorias");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "ConvocatoriaActividades");

            migrationBuilder.DropTable(
                name: "ConvocatoriaPasosPostulacion");

            migrationBuilder.DropTable(
                name: "ConvocatoriaProgramasRequeridos");

            migrationBuilder.DropTable(
                name: "ConvocatoriaRequirements");

            migrationBuilder.DropTable(
                name: "ConvocatoriaRequisitosVacante");

            migrationBuilder.DropTable(
                name: "ProgramasRequeridos");

            migrationBuilder.DropIndex(
                name: "IX_Convocatorias_CompanyId",
                table: "Convocatorias");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Convocatorias");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Convocatorias");

            migrationBuilder.RenameColumn(
                name: "CompanyId",
                table: "Convocatorias",
                newName: "SuccessRate");

            migrationBuilder.AlterColumn<string>(
                name: "Urgency",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AlterColumn<string>(
                name: "TipoPostulacion",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "RemuneracionEconomica",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "PerfilVacante",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Modality",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ModalidadVinculacion",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ModalidadTrabajo",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "EnlacePostulacion",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Duration",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "ActividadesDesarrollarJson",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ApplicationCount",
                table: "Convocatorias",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Company",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompanyLogo",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasosPostulacionJson",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProgramaRequerido",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RequirementsJson",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RequisitosVacanteJson",
                table: "Convocatorias",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
