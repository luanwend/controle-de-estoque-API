using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuanCaseApi.Persistence.Migrations
{
    public partial class recipientUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_AspNetUsers_RecipientUserId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_RecipientUserId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "RecipientUserId",
                table: "Messages");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RecipientUserId",
                table: "Messages",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_RecipientUserId",
                table: "Messages",
                column: "RecipientUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_AspNetUsers_RecipientUserId",
                table: "Messages",
                column: "RecipientUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
