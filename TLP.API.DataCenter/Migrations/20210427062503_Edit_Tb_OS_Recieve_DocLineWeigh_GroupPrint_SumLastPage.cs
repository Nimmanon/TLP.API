using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_Tb_OS_Recieve_DocLineWeigh_GroupPrint_SumLastPage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SumLastPage",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SumLastPage",
                table: "OS_Recieve_DocLineWeigh_GroupPrints");
        }
    }
}
