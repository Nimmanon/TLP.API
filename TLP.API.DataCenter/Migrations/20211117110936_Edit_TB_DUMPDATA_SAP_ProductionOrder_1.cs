using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_TB_DUMPDATA_SAP_ProductionOrder_1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductSpecificationID",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WO",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductSpecificationID",
                table: "DUMPDATA_SAP_ProductionResourceReportingPoints",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WO",
                table: "DUMPDATA_SAP_ProductionResourceReportingPoints",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionTaskMaterialConfirms_WO_ProductSpecificationID",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                columns: new[] { "WO", "ProductSpecificationID" });

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionResourceReportingPoints_WO_ProductSpecificationID",
                table: "DUMPDATA_SAP_ProductionResourceReportingPoints",
                columns: new[] { "WO", "ProductSpecificationID" });

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionOrderHeaders_WO_ProductSpecificationID",
                table: "DUMPDATA_SAP_ProductionOrderHeaders",
                columns: new[] { "WO", "ProductSpecificationID" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DUMPDATA_SAP_ProductionTaskMaterialConfirms_WO_ProductSpecificationID",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms");

            migrationBuilder.DropIndex(
                name: "IX_DUMPDATA_SAP_ProductionResourceReportingPoints_WO_ProductSpecificationID",
                table: "DUMPDATA_SAP_ProductionResourceReportingPoints");

            migrationBuilder.DropIndex(
                name: "IX_DUMPDATA_SAP_ProductionOrderHeaders_WO_ProductSpecificationID",
                table: "DUMPDATA_SAP_ProductionOrderHeaders");

            migrationBuilder.DropColumn(
                name: "ProductSpecificationID",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms");

            migrationBuilder.DropColumn(
                name: "WO",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms");

            migrationBuilder.DropColumn(
                name: "ProductSpecificationID",
                table: "DUMPDATA_SAP_ProductionResourceReportingPoints");

            migrationBuilder.DropColumn(
                name: "WO",
                table: "DUMPDATA_SAP_ProductionResourceReportingPoints");
        }
    }
}
