using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wall_aca_backend.Migrations
{
    /// <inheritdoc />
    public partial class AuthTokenEntityDbSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuthToken_Users_UserId",
                table: "AuthToken");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AuthToken",
                table: "AuthToken");

            migrationBuilder.RenameTable(
                name: "AuthToken",
                newName: "Tokens");

            migrationBuilder.RenameIndex(
                name: "IX_AuthToken_UserId",
                table: "Tokens",
                newName: "IX_Tokens_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tokens",
                table: "Tokens",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tokens_Users_UserId",
                table: "Tokens",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tokens_Users_UserId",
                table: "Tokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tokens",
                table: "Tokens");

            migrationBuilder.RenameTable(
                name: "Tokens",
                newName: "AuthToken");

            migrationBuilder.RenameIndex(
                name: "IX_Tokens_UserId",
                table: "AuthToken",
                newName: "IX_AuthToken_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AuthToken",
                table: "AuthToken",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AuthToken_Users_UserId",
                table: "AuthToken",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
