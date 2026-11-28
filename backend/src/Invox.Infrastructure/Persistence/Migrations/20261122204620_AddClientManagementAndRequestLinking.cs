using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddClientManagementAndRequestLinking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ClientId",
                table: "ProjectRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReturningClient",
                table: "ProjectRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    AuthorEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientNotes_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectRequests_ClientId",
                table: "ProjectRequests",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientNotes_ClientId",
                table: "ClientNotes",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientNotes_CreatedAtUtc",
                table: "ClientNotes",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_CreatedAtUtc",
                table: "Clients",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_Email",
                table: "Clients",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_Phone",
                table: "Clients",
                column: "Phone");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectRequests_Clients_ClientId",
                table: "ProjectRequests",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            // Safe data backfill for any existing ProjectRequests records in the database
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM [ProjectRequests])
                BEGIN
                    -- 1. Insert unique clients from existing project requests grouped by lower email
                    INSERT INTO [Clients] ([Id], [FullName], [Email], [Phone], [CompanyName], [CreatedAtUtc])
                    SELECT 
                        NEWID(),
                        MIN([FullName]),
                        LOWER(LTRIM(RTRIM([Email]))),
                        MIN([Phone]),
                        MIN([CompanyName]),
                        MIN([CreatedAtUtc])
                    FROM [ProjectRequests]
                    WHERE [Email] IS NOT NULL AND LTRIM(RTRIM([Email])) <> ''
                    GROUP BY LOWER(LTRIM(RTRIM([Email])));

                    -- 2. Link ProjectRequests to their newly created Client record
                    UPDATE pr
                    SET pr.[ClientId] = c.[Id]
                    FROM [ProjectRequests] pr
                    INNER JOIN [Clients] c ON LOWER(LTRIM(RTRIM(pr.[Email]))) = c.[Email];

                    -- 3. Mark returning client status for multiple requests
                    ;WITH RankedRequests AS (
                        SELECT [Id], ROW_NUMBER() OVER (PARTITION BY [ClientId] ORDER BY [CreatedAtUtc] ASC) as rn
                        FROM [ProjectRequests]
                        WHERE [ClientId] IS NOT NULL
                    )
                    UPDATE pr
                    SET pr.[IsReturningClient] = CASE WHEN r.rn > 1 THEN 1 ELSE 0 END
                    FROM [ProjectRequests] pr
                    INNER JOIN RankedRequests r ON pr.[Id] = r.[Id];
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectRequests_Clients_ClientId",
                table: "ProjectRequests");

            migrationBuilder.DropTable(
                name: "ClientNotes");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_ProjectRequests_ClientId",
                table: "ProjectRequests");

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "ProjectRequests");

            migrationBuilder.DropColumn(
                name: "IsReturningClient",
                table: "ProjectRequests");
        }
    }
}
