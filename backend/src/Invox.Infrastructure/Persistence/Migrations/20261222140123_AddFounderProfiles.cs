using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222140123_AddFounderProfiles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "FounderProfiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                RoleAr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                RoleEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                BioAr = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                BioEn = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                EducationAr = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                EducationEn = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                PhotoUrl = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                PortfolioUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                Phone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                WhatsAppUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                LinkedInUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                GitHubUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                DisplayOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                IsPublished = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FounderProfiles", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_FounderProfiles_DisplayOrder",
            table: "FounderProfiles",
            column: "DisplayOrder");

        migrationBuilder.CreateIndex(
            name: "IX_FounderProfiles_IsPublished",
            table: "FounderProfiles",
            column: "IsPublished");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FounderProfiles");
    }
}
