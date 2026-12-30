using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261230112008_RemovePartnerWebsiteUrl : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "WebsiteUrl",
            table: "Partners");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "WebsiteUrl",
            table: "Partners",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);
    }
}
