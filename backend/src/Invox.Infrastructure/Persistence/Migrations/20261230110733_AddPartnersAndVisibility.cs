using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261230110733_AddPartnersAndVisibility : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "ShowPartners",
            table: "SiteHeroSettings",
            type: "bit",
            nullable: false,
            defaultValue: true);

        migrationBuilder.CreateTable(
            name: "Partners",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                TagAr = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                TagEn = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                Description = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                LogoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                WebsiteUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                DisplayOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                IsPublished = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Partners", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Partners_DisplayOrder",
            table: "Partners",
            column: "DisplayOrder");

        migrationBuilder.CreateIndex(
            name: "IX_Partners_IsPublished",
            table: "Partners",
            column: "IsPublished");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Partners");

        migrationBuilder.DropColumn(
            name: "ShowPartners",
            table: "SiteHeroSettings");
    }
}
