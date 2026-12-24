using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261224103047_AddPageVisibilityToSiteHeroSettings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "ShowClients",
            table: "SiteHeroSettings",
            type: "bit",
            nullable: false,
            defaultValue: true);

        migrationBuilder.AddColumn<bool>(
            name: "ShowContact",
            table: "SiteHeroSettings",
            type: "bit",
            nullable: false,
            defaultValue: true);

        migrationBuilder.AddColumn<bool>(
            name: "ShowFounders",
            table: "SiteHeroSettings",
            type: "bit",
            nullable: false,
            defaultValue: true);

        migrationBuilder.AddColumn<bool>(
            name: "ShowProjects",
            table: "SiteHeroSettings",
            type: "bit",
            nullable: false,
            defaultValue: true);

        migrationBuilder.AddColumn<bool>(
            name: "ShowServices",
            table: "SiteHeroSettings",
            type: "bit",
            nullable: false,
            defaultValue: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ShowClients",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ShowContact",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ShowFounders",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ShowProjects",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ShowServices",
            table: "SiteHeroSettings");
    }
}
