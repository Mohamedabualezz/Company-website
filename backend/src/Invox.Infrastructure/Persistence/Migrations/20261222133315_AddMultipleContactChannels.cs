using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222133315_AddMultipleContactChannels : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "EmailsJson",
            table: "SiteContactSettings",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "FacebookUrlsJson",
            table: "SiteContactSettings",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "InstagramUrlsJson",
            table: "SiteContactSettings",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "PhonesJson",
            table: "SiteContactSettings",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "WhatsAppUrlsJson",
            table: "SiteContactSettings",
            type: "nvarchar(max)",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EmailsJson",
            table: "SiteContactSettings");

        migrationBuilder.DropColumn(
            name: "FacebookUrlsJson",
            table: "SiteContactSettings");

        migrationBuilder.DropColumn(
            name: "InstagramUrlsJson",
            table: "SiteContactSettings");

        migrationBuilder.DropColumn(
            name: "PhonesJson",
            table: "SiteContactSettings");

        migrationBuilder.DropColumn(
            name: "WhatsAppUrlsJson",
            table: "SiteContactSettings");
    }
}
