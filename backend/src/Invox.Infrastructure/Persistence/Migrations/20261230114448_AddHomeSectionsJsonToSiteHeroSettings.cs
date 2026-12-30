using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261230114448_AddHomeSectionsJsonToSiteHeroSettings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "HomeSectionsJson",
            table: "SiteHeroSettings",
            type: "nvarchar(max)",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "HomeSectionsJson",
            table: "SiteHeroSettings");
    }
}
