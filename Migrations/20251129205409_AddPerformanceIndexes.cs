using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class AddPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_Convocatorias_Status",
                table: "Convocatorias",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Convocatorias_Status_EndDate",
                table: "Convocatorias",
                columns: new[] { "Status", "EndDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Students_LastName",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_LoginAuditLogs_UserId_Timestamp",
                table: "LoginAuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_Convocatorias_Status",
                table: "Convocatorias");

            migrationBuilder.DropIndex(
                name: "IX_Convocatorias_Status_EndDate",
                table: "Convocatorias");

            migrationBuilder.CreateIndex(
                name: "IX_LoginAuditLogs_UserId",
                table: "LoginAuditLogs",
                column: "UserId");
        }
    }
}
