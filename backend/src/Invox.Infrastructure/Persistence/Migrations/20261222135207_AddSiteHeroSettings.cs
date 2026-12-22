using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222135207_AddSiteHeroSettings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SiteHeroSettings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BackgroundImageUrl = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                OverlayOpacity = table.Column<int>(type: "int", nullable: false),
                EyebrowAr = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                EyebrowEn = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                TitleAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                TitleEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                SubtitleAr = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                SubtitleEn = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                PrimaryCtaAr = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                PrimaryCtaEn = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                SecondaryCtaAr = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                SecondaryCtaEn = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Highlight1Ar = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Highlight1En = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Highlight2Ar = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Highlight2En = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Highlight3Ar = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Highlight3En = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Highlight4Ar = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Highlight4En = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SiteHeroSettings", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SiteHeroSettings");
    }
}
