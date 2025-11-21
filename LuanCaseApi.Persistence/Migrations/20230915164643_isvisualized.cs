using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuanCaseApi.Persistence.Migrations
{
    public partial class isvisualized : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isVisualized",
                table: "Messages",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isVisualized",
                table: "Messages");
        }
    }
}
