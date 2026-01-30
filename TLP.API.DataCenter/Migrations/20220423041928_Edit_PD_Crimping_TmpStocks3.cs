using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_PD_Crimping_TmpStocks3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatusOfOrder",
                table: "PD_Crimping_TmpStocks");

            migrationBuilder.AddColumn<int>(
                name: "StatusOfOrder",
                table: "PD_Crimping_TmpStock_ChangeLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatusOfOrder",
                table: "PD_Crimping_TmpStock_ChangeLogs");

            migrationBuilder.AddColumn<int>(
                name: "StatusOfOrder",
                table: "PD_Crimping_TmpStocks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
