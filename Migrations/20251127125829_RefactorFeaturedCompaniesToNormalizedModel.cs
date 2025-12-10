using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dippro_website_backEnd.Migrations
{
    /// <inheritdoc />
    public partial class RefactorFeaturedCompaniesToNormalizedModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeaturedCompanies");

            migrationBuilder.DropTable(
                name: "FeaturedTopCompanies");

            migrationBuilder.CreateTable(
                name: "AllyCompanies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    YearsAllied = table.Column<int>(type: "int", nullable: false),
                    WebsiteUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AllyCompanies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeaturedPeriods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturedPeriods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeaturedPeriodCompanies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeaturedPeriodId = table.Column<int>(type: "int", nullable: false),
                    AllyCompanyId = table.Column<int>(type: "int", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturedPeriodCompanies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeaturedPeriodCompanies_AllyCompanies_AllyCompanyId",
                        column: x => x.AllyCompanyId,
                        principalTable: "AllyCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeaturedPeriodCompanies_FeaturedPeriods_FeaturedPeriodId",
                        column: x => x.FeaturedPeriodId,
                        principalTable: "FeaturedPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeaturedPeriodTopCompanies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeaturedPeriodId = table.Column<int>(type: "int", nullable: false),
                    AllyCompanyId = table.Column<int>(type: "int", nullable: false),
                    HighlightReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InternsCount = table.Column<int>(type: "int", nullable: false),
                    SatisfactionPercentage = table.Column<int>(type: "int", nullable: false),
                    YearsAlliedAtPeriod = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturedPeriodTopCompanies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeaturedPeriodTopCompanies_AllyCompanies_AllyCompanyId",
                        column: x => x.AllyCompanyId,
                        principalTable: "AllyCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeaturedPeriodTopCompanies_FeaturedPeriods_FeaturedPeriodId",
                        column: x => x.FeaturedPeriodId,
                        principalTable: "FeaturedPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AllyCompanies_Name",
                table: "AllyCompanies",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeaturedPeriodCompanies_AllyCompanyId",
                table: "FeaturedPeriodCompanies",
                column: "AllyCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturedPeriodCompanies_FeaturedPeriodId_AllyCompanyId",
                table: "FeaturedPeriodCompanies",
                columns: new[] { "FeaturedPeriodId", "AllyCompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeaturedPeriods_Name",
                table: "FeaturedPeriods",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeaturedPeriodTopCompanies_AllyCompanyId",
                table: "FeaturedPeriodTopCompanies",
                column: "AllyCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturedPeriodTopCompanies_FeaturedPeriodId",
                table: "FeaturedPeriodTopCompanies",
                column: "FeaturedPeriodId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeaturedPeriodCompanies");

            migrationBuilder.DropTable(
                name: "FeaturedPeriodTopCompanies");

            migrationBuilder.DropTable(
                name: "AllyCompanies");

            migrationBuilder.DropTable(
                name: "FeaturedPeriods");

            migrationBuilder.CreateTable(
                name: "FeaturedCompanies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PeriodName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturedCompanies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeaturedTopCompanies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HighlightReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternsCount = table.Column<int>(type: "int", nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PeriodName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SatisfactionPercentage = table.Column<int>(type: "int", nullable: false),
                    YearsAllied = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturedTopCompanies", x => x.Id);
                });
        }
    }
}
