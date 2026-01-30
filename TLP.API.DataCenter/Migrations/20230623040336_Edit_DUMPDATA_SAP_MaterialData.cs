using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_DUMPDATA_SAP_MaterialData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MaximumLotSizeQuantity",
                table: "DUMPDATA_SAP_MaterialDatas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MinimumLotSizeQuantity",
                table: "DUMPDATA_SAP_MaterialDatas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PlannedDeliveryDuration",
                table: "DUMPDATA_SAP_MaterialDatas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RM_MaximumLotSizeQuantity",
                table: "DUMPDATA_SAP_MaterialDatas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RM_MinimumLotSizeQuantity",
                table: "DUMPDATA_SAP_MaterialDatas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RM_PlannedDeliveryDuration",
                table: "DUMPDATA_SAP_MaterialDatas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RM_ProductPacking",
                table: "DUMPDATA_SAP_MaterialDatas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaximumLotSizeQuantity",
                table: "DUMPDATA_SAP_MaterialDatas");

            migrationBuilder.DropColumn(
                name: "MinimumLotSizeQuantity",
                table: "DUMPDATA_SAP_MaterialDatas");

            migrationBuilder.DropColumn(
                name: "PlannedDeliveryDuration",
                table: "DUMPDATA_SAP_MaterialDatas");

            migrationBuilder.DropColumn(
                name: "RM_MaximumLotSizeQuantity",
                table: "DUMPDATA_SAP_MaterialDatas");

            migrationBuilder.DropColumn(
                name: "RM_MinimumLotSizeQuantity",
                table: "DUMPDATA_SAP_MaterialDatas");

            migrationBuilder.DropColumn(
                name: "RM_PlannedDeliveryDuration",
                table: "DUMPDATA_SAP_MaterialDatas");

            migrationBuilder.DropColumn(
                name: "RM_ProductPacking",
                table: "DUMPDATA_SAP_MaterialDatas");
        }
    }
}
