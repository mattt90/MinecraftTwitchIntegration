using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinecraftTwitchIntegration.Migrations
{
    /// <inheritdoc />
    public partial class VaultRunindex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_VaultRuns_VaultSessionId_PlayerId",
                table: "VaultRuns",
                columns: new[] { "VaultSessionId", "PlayerId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VaultRuns_VaultSessionId_PlayerId",
                table: "VaultRuns");
        }
    }
}
