using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_Production_With_SAP : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_ProductionOrderHeaders",
                columns: table => new
                {
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionLotID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionOrderStatusID = table.Column<int>(type: "int", nullable: false),
                    ProductionOrderStatusText = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ProductionRequestID = table.Column<long>(type: "bigint", nullable: false),
                    MainOrder = table.Column<bool>(type: "bit", nullable: false),
                    SO = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    WO = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ProductSpecificationID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ReleasedExecutionModelID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ReleasedExecutionModelVersionID = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ProductID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ProductText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ProductCategoryID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CreateOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestedStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestedEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EarliestStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LatestStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EarliestEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LatestEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChangedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlanedQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    FullfillQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    ScrapFactor = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    OpenQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    _5000_StatusFinished = table.Column<bool>(type: "bit", nullable: true),
                    _5000_ConfirmQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    _5500_StatusFinished = table.Column<bool>(type: "bit", nullable: true),
                    _5500_ConfirmQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    _7000_StatusFinished = table.Column<bool>(type: "bit", nullable: true),
                    _7000_ConfirmQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    _7100_StatusFinished = table.Column<bool>(type: "bit", nullable: true),
                    _7100_ConfirmQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    _7200_StatusFinished = table.Column<bool>(type: "bit", nullable: true),
                    _7200_ConfirmQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    _8000_StatusFinished = table.Column<bool>(type: "bit", nullable: true),
                    _8000_ConfirmQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    _8900_StatusFinished = table.Column<bool>(type: "bit", nullable: true),
                    _8900_ConfirmQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    _9000_StatusFinished = table.Column<bool>(type: "bit", nullable: true),
                    _9000_ConfirmQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    Stock_WH06_Common = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    Stock_WH06_Customer = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    DumpDateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_ProductionOrderHeaders", x => x.ProductionOrderID);
                });

            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_ProductionResourceReportingPoints",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionLotID = table.Column<long>(type: "bigint", nullable: false),
                    OperationID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ResourceID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ReportingPointID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ResourceFinished = table.Column<bool>(type: "bit", nullable: false),
                    NumberOfResources = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    ActualProcessingTime = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    PlannedQuantity = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    TotalConfirmedYield = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    TotalConfirmedScrap = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    OpenQuantity = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    DumpDateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_ProductionResourceReportingPoints", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionLotID = table.Column<long>(type: "bigint", nullable: false),
                    TaskID = table.Column<long>(type: "bigint", nullable: false),
                    StatusID = table.Column<int>(type: "int", nullable: false),
                    StatusText = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    OperationTypeText = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    InputProductID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    InputProductText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    IdentifiedStockID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    OpenQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    PlannedQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    TotalConfirmedQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    DumpDateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_ProductionTaskMaterialConfirms", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionOrderHeaders_ChangedOn",
                table: "DUMPDATA_SAP_ProductionOrderHeaders",
                column: "ChangedOn");

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionOrderHeaders_DumpDateTime",
                table: "DUMPDATA_SAP_ProductionOrderHeaders",
                column: "DumpDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionOrderHeaders_MainOrder",
                table: "DUMPDATA_SAP_ProductionOrderHeaders",
                column: "MainOrder");

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionOrderHeaders_ProductionOrderID_ProductionLotID",
                table: "DUMPDATA_SAP_ProductionOrderHeaders",
                columns: new[] { "ProductionOrderID", "ProductionLotID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionResourceReportingPoints_DumpDateTime",
                table: "DUMPDATA_SAP_ProductionResourceReportingPoints",
                column: "DumpDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionResourceReportingPoints_ProductionOrderID_ProductionLotID",
                table: "DUMPDATA_SAP_ProductionResourceReportingPoints",
                columns: new[] { "ProductionOrderID", "ProductionLotID" });

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionTaskMaterialConfirms_DumpDateTime",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                column: "DumpDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionTaskMaterialConfirms_ProductionOrderID_ProductionLotID",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                columns: new[] { "ProductionOrderID", "ProductionLotID" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_ProductionOrderHeaders");

            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_ProductionResourceReportingPoints");

            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_ProductionTaskMaterialConfirms");
        }
    }
}
