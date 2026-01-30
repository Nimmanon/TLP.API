using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_Tb_DUMPDATA_SAP_ProductData_Add_UnitPrice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "DUMPDATA_SAP_PurchaseOrderMonitorings",
                type: "decimal(14,4)",
                precision: 14,
                scale: 4,
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "DUMPDATA_SAP_PurchaseOrderMonitorings");
        }
    }
}
