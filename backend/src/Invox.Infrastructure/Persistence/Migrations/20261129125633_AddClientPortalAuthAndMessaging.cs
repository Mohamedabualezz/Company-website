using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddClientPortalAuthAndMessaging : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AvatarUrl",
                table: "Clients",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ClientId",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ClientMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SenderRole = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    SenderName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Body = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    IsReadByAdmin = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsReadByClient = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientMessages_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientMessages_ProjectRequests_ProjectRequestId",
                        column: x => x.ProjectRequestId,
                        principalTable: "ProjectRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientMessages_ClientId",
                table: "ClientMessages",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientMessages_ClientId_IsReadByAdmin",
                table: "ClientMessages",
                columns: new[] { "ClientId", "IsReadByAdmin" });

            migrationBuilder.CreateIndex(
                name: "IX_ClientMessages_ClientId_IsReadByClient",
                table: "ClientMessages",
                columns: new[] { "ClientId", "IsReadByClient" });

            migrationBuilder.CreateIndex(
                name: "IX_ClientMessages_CreatedAtUtc",
                table: "ClientMessages",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_ClientMessages_ProjectRequestId",
                table: "ClientMessages",
                column: "ProjectRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientMessages");

            migrationBuilder.DropColumn(
                name: "AvatarUrl",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "AspNetUsers");
        }
    }
}
