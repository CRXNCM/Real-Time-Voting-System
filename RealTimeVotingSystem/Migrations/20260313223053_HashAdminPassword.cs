using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealTimeVotingSystem.Migrations
{
    /// <inheritdoc />
    public partial class HashAdminPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AdminUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "12A8E54DAC27D9313E3CEABF11B7788D5C1C5C830078001A42B6F084B9E4E171");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AdminUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "ChangeThisStrongPassword!");
        }
    }
}
