using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class AddResumeSubmissionToConvocatorias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Students_LastName",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_LoginAuditLogs_UserId_Timestamp",
                table: "LoginAuditLogs");

            migrationBuilder.CreateTable(
                name: "ResumeSubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConvocatoriaId = table.Column<int>(type: "int", nullable: false),
                    StudentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StudentCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IdentificationNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ResumeFilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResumeSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResumeSubmissions_Convocatorias_ConvocatoriaId",
                        column: x => x.ConvocatoriaId,
                        principalTable: "Convocatorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoginAuditLogs_UserId",
                table: "LoginAuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ResumeSubmissions_ConvocatoriaId",
                table: "ResumeSubmissions",
                column: "ConvocatoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_ResumeSubmissions_ConvocatoriaId_CreatedAt",
                table: "ResumeSubmissions",
                columns: new[] { "ConvocatoriaId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResumeSubmissions");

            migrationBuilder.DropIndex(
                name: "IX_LoginAuditLogs_UserId",
                table: "LoginAuditLogs");

            migrationBuilder.CreateIndex(
                name: "IX_Students_LastName",
                table: "Students",
                column: "LastName");

            migrationBuilder.CreateIndex(
                name: "IX_LoginAuditLogs_UserId_Timestamp",
                table: "LoginAuditLogs",
                columns: new[] { "UserId", "Timestamp" });
        }
    }
}
