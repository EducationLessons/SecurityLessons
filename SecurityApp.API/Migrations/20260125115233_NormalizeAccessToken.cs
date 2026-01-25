using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecurityApp.API.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeAccessToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "AccessTokens");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AccessTokens");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AccessTokens");

            migrationBuilder.DropColumn(
                name: "Roles",
                table: "AccessTokens");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "AccessTokens");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "AccessTokens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AccessTokens",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AccessTokens",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Roles",
                table: "AccessTokens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "AccessTokens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
