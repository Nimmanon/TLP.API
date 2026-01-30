using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_TB_DUMPDATA_SAP_ProductionOrderHeader_1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AS_ConsumtionMatStatus",
                table: "DUMPDATA_SAP_ProductionOrderHeaders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SM_ConsumtionMatStatus",
                table: "DUMPDATA_SAP_ProductionOrderHeaders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "SM_Fullfill",
                table: "DUMPDATA_SAP_ProductionOrderHeaders",
                type: "decimal(16,2)",
                precision: 16,
                scale: 2,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AS_ConsumtionMatStatus",
                table: "DUMPDATA_SAP_ProductionOrderHeaders");

            migrationBuilder.DropColumn(
                name: "SM_ConsumtionMatStatus",
                table: "DUMPDATA_SAP_ProductionOrderHeaders");

            migrationBuilder.DropColumn(
                name: "SM_Fullfill",
                table: "DUMPDATA_SAP_ProductionOrderHeaders");
        }
    }
}
