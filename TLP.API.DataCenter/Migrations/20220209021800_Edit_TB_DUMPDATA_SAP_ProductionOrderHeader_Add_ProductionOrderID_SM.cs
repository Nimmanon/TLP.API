using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_TB_DUMPDATA_SAP_ProductionOrderHeader_Add_ProductionOrderID_SM : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ProductionOrderID_SM",
                table: "DUMPDATA_SAP_ProductionOrderHeaders",
                type: "bigint",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductionOrderID_SM",
                table: "DUMPDATA_SAP_ProductionOrderHeaders");
        }
    }
}
