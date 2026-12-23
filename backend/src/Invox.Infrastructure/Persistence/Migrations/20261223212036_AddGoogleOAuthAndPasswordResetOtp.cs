using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261223212036_AddGoogleOAuthAndPasswordResetOtp : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OAuthAuthTransactions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Provider = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                StateHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                NonceHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                ProtectedCodeVerifier = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                ReturnUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                Language = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ConsumedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OAuthAuthTransactions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "OAuthExchangeCodes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CodeHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                ReturnUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ConsumedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OAuthExchangeCodes", x => x.Id);
                table.ForeignKey(
                    name: "FK_OAuthExchangeCodes_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PasswordResetOtps",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EmailHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                OtpSalt = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                OtpHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                AttemptCount = table.Column<int>(type: "int", nullable: false),
                LastSentAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ConsumedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                ResetTokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                ResetTokenExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                ResetTokenConsumedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                RequestedIpHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PasswordResetOtps", x => x.Id);
                table.ForeignKey(
                    name: "FK_PasswordResetOtps_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_OAuthAuthTransactions_ExpiresAtUtc",
            table: "OAuthAuthTransactions",
            column: "ExpiresAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_OAuthAuthTransactions_StateHash",
            table: "OAuthAuthTransactions",
            column: "StateHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OAuthExchangeCodes_CodeHash",
            table: "OAuthExchangeCodes",
            column: "CodeHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OAuthExchangeCodes_ExpiresAtUtc",
            table: "OAuthExchangeCodes",
            column: "ExpiresAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_OAuthExchangeCodes_UserId",
            table: "OAuthExchangeCodes",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_PasswordResetOtps_EmailHash_CreatedAtUtc",
            table: "PasswordResetOtps",
            columns: new[] { "EmailHash", "CreatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_PasswordResetOtps_ExpiresAtUtc",
            table: "PasswordResetOtps",
            column: "ExpiresAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_PasswordResetOtps_ResetTokenHash",
            table: "PasswordResetOtps",
            column: "ResetTokenHash",
            unique: true,
            filter: "[ResetTokenHash] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_PasswordResetOtps_UserId",
            table: "PasswordResetOtps",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OAuthAuthTransactions");

        migrationBuilder.DropTable(
            name: "OAuthExchangeCodes");

        migrationBuilder.DropTable(
            name: "PasswordResetOtps");
    }
}
