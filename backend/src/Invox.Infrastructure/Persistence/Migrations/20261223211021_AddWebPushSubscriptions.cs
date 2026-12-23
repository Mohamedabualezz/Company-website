using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261223211021_AddWebPushSubscriptions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PushSubscriptions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClientId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                AudienceRole = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Endpoint = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                EndpointHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                P256dh = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                Auth = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                UserAgent = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                LastUsedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PushSubscriptions", x => x.Id);
                table.ForeignKey(
                    name: "FK_PushSubscriptions_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PushSubscriptions_AudienceRole_UserId",
            table: "PushSubscriptions",
            columns: new[] { "AudienceRole", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_PushSubscriptions_ClientId",
            table: "PushSubscriptions",
            column: "ClientId");

        migrationBuilder.CreateIndex(
            name: "IX_PushSubscriptions_EndpointHash",
            table: "PushSubscriptions",
            column: "EndpointHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PushSubscriptions_UserId",
            table: "PushSubscriptions",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PushSubscriptions");
    }
}
