using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuanCaseApi.Persistence.Migrations
{
    public partial class permissoes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Permission",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Permission",
                table: "AspNetUsers");
        }
    }
}
