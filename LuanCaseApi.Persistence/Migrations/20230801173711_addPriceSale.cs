using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuanCaseApi.Persistence.Migrations
{
    public partial class addPriceSale : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "PriceSale",
                table: "Products",
                type: "double",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PriceSale",
                table: "Products");
        }
    }
}
