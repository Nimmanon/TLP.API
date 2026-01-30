using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_TB_DUMPDATA_SAP_ProductionTaskMaterialConfirm_Add_Uom : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OpenQuantityUom",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlannedQuantityUom",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TotalConfirmedQuantityUom",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OpenQuantityUom",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms");

            migrationBuilder.DropColumn(
                name: "PlannedQuantityUom",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms");

            migrationBuilder.DropColumn(
                name: "TotalConfirmedQuantityUom",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms");
        }
    }
}
