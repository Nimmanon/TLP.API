using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_DB_CalProduction_v3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BomChange",
                table: "CAL_SeqProduction_SupplyOpen");

            migrationBuilder.DropColumn(
                name: "BomChangeRate",
                table: "CAL_SeqProduction_SupplyOpen");

            migrationBuilder.DropColumn(
                name: "BomRegular",
                table: "CAL_SeqProduction_SupplyOpen");

            migrationBuilder.AddColumn<decimal>(
                name: "BomChangeRate",
                table: "CAL_SeqProduction_Header",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BomChangeRate",
                table: "CAL_SeqProduction_Header");

            migrationBuilder.AddColumn<bool>(
                name: "BomChange",
                table: "CAL_SeqProduction_SupplyOpen",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "BomChangeRate",
                table: "CAL_SeqProduction_SupplyOpen",
                type: "decimal(16,2)",
                precision: 16,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "BomRegular",
                table: "CAL_SeqProduction_SupplyOpen",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
