using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261230004028_AddBackgroundVideoUrlToSiteHeroSettings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "BackgroundVideoUrl",
            table: "SiteHeroSettings",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "BackgroundVideoUrl",
            table: "SiteHeroSettings");
    }
}
