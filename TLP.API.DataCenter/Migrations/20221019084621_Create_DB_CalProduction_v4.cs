using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_DB_CalProduction_v4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Level1",
                table: "CAL_SeqProduction_StockOnhand");

            migrationBuilder.DropColumn(
                name: "Level2",
                table: "CAL_SeqProduction_StockOnhand");

            migrationBuilder.AddColumn<int>(
                name: "CalSequence",
                table: "CAL_SeqProduction_SupplyOpen",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "NotEnough",
                table: "CAL_SeqProduction_SupplyOpen",
                type: "decimal(16,2)",
                precision: 16,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "BomChangeRate",
                table: "CAL_SeqProduction_Header",
                type: "decimal(16,2)",
                precision: 16,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CalSequence",
                table: "CAL_SeqProduction_SupplyOpen");

            migrationBuilder.DropColumn(
                name: "NotEnough",
                table: "CAL_SeqProduction_SupplyOpen");

            migrationBuilder.AddColumn<bool>(
                name: "Level1",
                table: "CAL_SeqProduction_StockOnhand",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Level2",
                table: "CAL_SeqProduction_StockOnhand",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<decimal>(
                name: "BomChangeRate",
                table: "CAL_SeqProduction_Header",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(16,2)",
                oldPrecision: 16,
                oldScale: 2);
        }
    }
}
